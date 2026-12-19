# Rebuilding the opening

The runtime artifacts live in Assets/StreamingAssets and Assets/_Project/Data/Resources/Prologue. The Unity player requires no Python, network access or voice service. The video is deliberately silent. Opening.cs controls picture timing and the two audio stems.

For an offline render, copy this folder to a new scratch directory on a Windows machine with FFmpeg on PATH, OpenGL 3.3, Impact and Arial Bold. Install the Python packages from requirements.txt in a dedicated environment. Supply kokoro-v1.0.onnx and voices-v1.0.bin from [the Kokoro ONNX release](https://github.com/thewh1teagle/kokoro-onnx/releases/tag/model-files-v1.0). Keep the model binaries outside the project. The narrator blends the George and Daniel voice presets. Emma voices the emergency dispatch.

1. Run `python voice.py` once in an empty render directory. Voice files are cached by cue number. Use a fresh directory after changing the text.
2. Run `python mix.py`. It derives each cue and camera cut from the recorded sample lengths. It also writes the music, effects, subtitles and a stereo preview mix.
3. Run `python film.py render` for the 24 fps in-game movie. Use `python film.py all full` for stills or `python boards.py full` for the concept studies.
4. Copy PrologueCompat.mp4 to Assets/StreamingAssets/Prologue.mp4 and Opening.json, Narration.ogg and Atmosphere.ogg to Assets/_Project/Data/Resources/Prologue. Preserve Unity .meta files.
5. In the Unity editor batch PlayMode test command, add `-fullPrologue` to include natural completion. The normal batch test skips after validating the renderer and pause controls.

The opening establishes the collapse in 2049 and revisits the city in 2051. The station number connects the shots to the ward. Keep late-game evidence out of the narration.
