import numpy as np,onnxruntime as ort,soundfile as sf
from kokoro_onnx import Kokoro
from pathlib import Path
opt=ort.SessionOptions()
opt.intra_op_num_threads=5
k=Kokoro.from_session(ort.InferenceSession('kokoro-v1.0.onnx',opt,providers=['CPUExecutionProvider']),'voices-v1.0.bin')
v=k.voices
print(list(v.keys()))
for i,l in enumerate(Path('story.txt').read_text('utf8').splitlines()+['radio|0|All stations. Please, stand by.']):
 if Path(f'vo{i}.wav').exists():continue
 text=l.split('|')[-1].replace('YEAR 2049','Year twenty forty-nine.').replace('TWO YEARS LATER – 2051','Two years later. Twenty fifty-one.').replace('BLACKOUT','Blackout').replace('WHEN THE LIGHTS GO OUT, HUMANITY FIGHTS TO SURVIVE.', 'When the lights go out, humanity fights to survive.')
 voice=.64*v['bm_george']+.36*v['bm_daniel'] if i!=47 else 'bf_emma'
 y,sr=k.create(text,voice=voice,speed=.91 if i not in (0,7,20,21,34,35,36,41,44,45,46) else .84,lang='en-gb')
 sf.write(f'vo{i}.wav',y,sr)
 print(i,round(len(y)/sr,2),text,flush=True)
