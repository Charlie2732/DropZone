// DropZone audio player (contracts/audio-interop.md).
// Plays sound that C# has already synthesized. Holds no game rules and makes no network requests.

let ctx = null;
let master = null;
let paused = false;       // the player has paused: the context stays suspended

// Music, one entry per song (010 contracts). A whole loop arrives in chunks. The first song's first few
// seconds (the "head") can play before the rest is ready, and the looping buffer then takes over at exactly
// the sample where the head ends.
const songs = new Map();   // track → { buffer, filled, ready, head }
let wanted = null;         // a track asked for that cannot play yet; the current music goes on meanwhile
let headSource = null;     // playing a head, while its loop is not ready
let headSong = null;       // the song headSource belongs to
let headStartedAt = 0;     // ctx.currentTime when the head started
let loopSource = null;     // playing a looped song

/** Creates the audio context. Returns false (and does nothing more) if Web Audio is unavailable. */
export function init() {
    if (ctx) {
        return true;
    }

    try {
        const AudioContextType = window.AudioContext || window.webkitAudioContext;
        if (!AudioContextType) {
            return false;
        }

        const context = new AudioContextType();
        const gain = context.createGain();
        gain.gain.value = 1;
        gain.connect(context.destination);

        // Browsers keep the context suspended until a real user gesture (003 research.md R7). For a touch,
        // the gesture counts when the finger lifts, not when it lands; and a phone call can suspend the
        // context again later. So keep listening, and resume whenever it is not running (005 research.md R6).
        const unlock = () => {
            if (context.state !== "running" && !document.hidden) {
                resumeUnlessPaused(context);
            }
        };
        for (const type of ["pointerdown", "pointerup", "touchend", "click", "keydown"]) {
            document.addEventListener(type, unlock, true);
        }

        // Pause with the game while the tab is hidden.
        document.addEventListener("visibilitychange", () => {
            if (document.hidden) {
                context.suspend().catch(() => { });
            } else {
                resumeUnlessPaused(context);
            }
        });

        ctx = context;
        master = gain;
        return true;
    } catch {
        ctx = null;
        master = null;
        return false;
    }
}

/**
 * Adds the next chunk of a song. Its buffer is created on the first chunk. Once headSamples have arrived
 * (0: no head) the head can play; once all totalSamples have arrived the seamless loop is ready.
 */
export function appendMusic(track, pcm16, sampleRate, totalSamples, headSamples) {
    if (!ctx) {
        return;
    }

    let song = songs.get(track);
    if (!song) {
        song = { buffer: ctx.createBuffer(1, totalSamples, sampleRate), filled: 0, ready: false, head: null };
        songs.set(track, song);
    }

    const samples = pcm16ToFloats(pcm16);
    song.buffer.copyToChannel(samples, 0, song.filled);
    song.filled += samples.length;

    if (!song.head && headSamples > 0 && song.filled >= headSamples && song.filled < song.buffer.length) {
        const part = new Float32Array(headSamples);
        song.buffer.copyFromChannel(part, 0, 0);
        song.head = ctx.createBuffer(1, headSamples, sampleRate);
        song.head.copyToChannel(part, 0);
        if (wanted === track) {
            startMusic(track);
        }
    }

    if (!song.ready && song.filled >= song.buffer.length) {
        song.ready = true;
        if (headSource && headSong === song) {
            takeOverFromHead();
        } else if (wanted === track) {
            startMusic(track);
        }
    }
}

/**
 * Starts a song from the beginning. If not even its head is ready yet, it is remembered, whatever plays now
 * goes on, and it starts as soon as it can.
 */
export function startMusic(track) {
    if (!ctx) {
        return;
    }

    const song = songs.get(track);
    if (!song?.ready && !song?.head) {
        wanted = track;
        return;
    }

    wanted = null;
    stopSources();

    if (song.ready) {
        startLoop(song, ctx.currentTime, 0);
    } else {
        headSource = play(song.head, false, ctx.currentTime, 0);
        headSong = song;
        headStartedAt = ctx.currentTime;
    }
}

export function stopMusic() {
    if (!ctx) {
        return;
    }

    wanted = null;
    stopSources();
}

// Sound effects, by name. A new play of an effect stops the same effect if it still sounds, so
// fast landings do not pile up (US4-4); different effects can overlap.
const effects = new Map();        // name → AudioBuffer
const playingEffects = new Map(); // name → AudioBufferSourceNode

/** Stores a rendered effect under its name. */
export function loadEffect(name, pcm16, sampleRate) {
    if (!ctx) {
        return;
    }

    effects.set(name, pcm16ToAudioBuffer(pcm16, sampleRate));
}

/** Plays an effect through the master gain. Unknown names are ignored. */
export function playEffect(name) {
    if (!ctx || !effects.has(name)) {
        return;
    }

    const previous = playingEffects.get(name);
    if (previous) {
        stopNode(previous);
    }

    const source = play(effects.get(name), false, ctx.currentTime, 0);
    playingEffects.set(name, source);
    source.onended = () => {
        if (playingEffects.get(name) === source) {
            playingEffects.delete(name);
        }
    };
}

/** Turns all sound off or on with a 10 ms ramp: silent well within 0.1 s, and no click (FR-018). */
export function setMuted(muted) {
    if (!ctx) {
        return;
    }

    master.gain.setTargetAtTime(muted ? 0 : 1, ctx.currentTime, 0.01);
}

/** Freezes all sound where it is. A suspended context stops its clock, so the song keeps its place. */
export function pauseAudio() {
    if (!ctx) {
        return;
    }

    paused = true;
    ctx.suspend().catch(() => { });
}

/** Continues from where pauseAudio froze the sound. While the tab is hidden it waits for the return. */
export function resumeAudio() {
    if (!ctx) {
        return;
    }

    paused = false;
    if (!document.hidden) {
        resumeUnlessPaused(ctx);
    }
}

function resumeUnlessPaused(context) {
    if (!paused) {
        context.resume().catch(() => { });
    }
}

/** The loop is ready while the head plays: schedule it to continue where the head ends. */
function takeOverFromHead() {
    const headEnd = headStartedAt + headSong.head.duration;
    if (headEnd > ctx.currentTime + 0.05) {
        startLoop(headSong, headEnd, headSong.head.duration);
    } else {
        // The head already ran out: continue right away from where it stopped.
        stopHead();
        startLoop(headSong, ctx.currentTime, headSong.head.duration);
    }
}

function startLoop(song, when, offset) {
    loopSource = play(song.buffer, true, when, offset);
}

function play(buffer, loop, when, offset) {
    const source = ctx.createBufferSource();
    source.buffer = buffer;
    source.loop = loop;
    source.connect(master);
    source.start(when, offset);
    return source;
}

function stopSources() {
    stopHead();
    if (loopSource) {
        stopNode(loopSource);
        loopSource = null;
    }
}

function stopHead() {
    if (headSource) {
        stopNode(headSource);
        headSource = null;
    }
}

function stopNode(node) {
    try {
        node.stop();
    } catch {
        // already stopped
    }
    node.disconnect();
}

/** Decodes 16-bit little-endian mono PCM into float samples. */
function pcm16ToFloats(bytes) {
    const view = new DataView(bytes.buffer, bytes.byteOffset, bytes.byteLength);
    const count = bytes.byteLength >> 1;
    const out = new Float32Array(count);
    for (let i = 0; i < count; i++) {
        out[i] = view.getInt16(i * 2, true) / 32767;
    }
    return out;
}

/** Turns 16-bit PCM bytes into an AudioBuffer. */
function pcm16ToAudioBuffer(bytes, sampleRate) {
    const samples = pcm16ToFloats(bytes);
    const buffer = ctx.createBuffer(1, samples.length, sampleRate);
    buffer.copyToChannel(samples, 0);
    return buffer;
}
