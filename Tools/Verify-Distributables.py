"""Check that the local test builds contain the reviewed cinematic and runtime.

Run with Python 3.10+ and a path containing the Windows ZIP, APK and AAB.
This does not verify store credentials, signing identities or device behavior.
"""
import hashlib
import json
import sys
import zipfile
from pathlib import Path

project = Path(__file__).resolve().parents[1] / 'BLACKOUT'
assets = project / 'Assets'


def digest(stream):
    h = hashlib.sha256()
    while buf := stream.read(2 ** 20):
        h.update(buf)
    return h.hexdigest()


def require(condition, message):
    if not condition:
        raise ValueError(message)


def check(out):
    with (assets / 'StreamingAssets/Prologue.mp4').open('rb') as source:
        movie = digest(source)
    info = json.loads((assets / '_Project/Data/Resources/Prologue/Opening.json').read_text('utf-8'))
    last = 0
    for cue in info['cues']:
        require(last <= cue['start'] < cue['end'] <= info['duration'], 'Nonsequential captions')
        last = cue['end']
    require(info['duration'] == 171 and len(info['cues']) == 48, 'Review timing expectations')
    files = [
        ('BLACKOUT-Windows-x64.zip', 'BLACKOUT/BLACKOUT_Data/StreamingAssets/Prologue.mp4'),
        ('BLACKOUT-Android-ARM64.apk', 'assets/Prologue.mp4'),
        ('BLACKOUT-Android-ARM64.aab', 'base/assets/Prologue.mp4'),
    ]
    for name, media in files:
        p = out / name
        with zipfile.ZipFile(p) as z:
            require(z.testzip() is None, f'Damaged archive {name}')
            for path in z.namelist():
                require('..' not in path.split('/') and not path.startswith('/'), 'Unsafe archive path')
                require(not path.lower().endswith(('.jks','.keystore','.pfx')), 'Unexpected signing material')
            with z.open(media) as stream:
                require(digest(stream) == movie, f'Wrong prologue in {name}')
            if p.suffix == '.zip':
                for file in ('BLACKOUT.exe', 'UnityPlayer.dll', 'BLACKOUT_Data/globalgamemanagers'):
                    require(z.getinfo('BLACKOUT/' + file).file_size > 0, file)
                code = z.read('BLACKOUT/BLACKOUT_Data/Managed/Blackout.World.dll')
                for symbol in (b'Pumpworks', b'OpeningTimeline', b'BunkerView', b'StreetDetails'):
                    require(symbol in code, f'Missing {symbol}')
            else:
                base = 'base/' if p.suffix == '.aab' else ''
                for lib in ('libil2cpp.so','libunity.so'):
                    path = base + 'lib/arm64-v8a/' + lib
                    require(z.getinfo(path).file_size > 100000, path)
                if p.suffix == '.apk':
                    require(z.getinfo(media).compress_type == zipfile.ZIP_STORED, 'APK film must be seekable')
                else:
                    require('BundleConfig.pb' in z.namelist(), 'Missing bundle config')
        with p.open('rb') as src:
            print(digest(src), ' ', name, sep='')


if __name__ == '__main__':
    check(Path(sys.argv[1]))
