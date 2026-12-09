from PIL import Image,ImageDraw,ImageFont
from pathlib import Path
import json
root=Path('E:/UnityProgram/VirtualView/ArtSource/WitchGarden')
rows=json.loads((root/'asset_manifest.json').read_text(encoding='utf-8-sig'))
names=['温室','星辉树','藤蔓桥','浮岛','月光铃花','星光百合','紫藤模块','魔法浇水壶','光镜机关','星灯笼','观景亭','望远镜','石作模块','小魔女向导']
font=ImageFont.truetype('C:/Windows/Fonts/simhei.ttf',24)
title=ImageFont.truetype('C:/Windows/Fonts/simhei.ttf',38)
sheet=Image.new('RGB',(1800,2080),'#121e2a');d=ImageDraw.Draw(sheet)
d.text((30,25),'魔女浮空植物园 · 十四类三维模型',font=title,fill='#f2dca2')
for i,row in enumerate(rows):
    x=20+(i%4)*445;y=95+(i//4)*490
    im=Image.open(root/'Previews'/f"{row['asset']}_Beauty.png").convert('RGB');im.thumbnail((430,430));sheet.paste(im,(x,y))
    d.text((x+8,y+439),f'{i+1:02d} {names[i]}',font=font,fill='#f5e7d1')
sheet.save(root/'Previews/All14_Overview.jpg',quality=94)
for page in range(4):
    chunk=rows[page*4:(page+1)*4]
    canvas=Image.new('RGB',(1800,100+len(chunk)*490),'#121e2a');draw=ImageDraw.Draw(canvas)
    draw.text((28,22),f'三维模型多视角检查 {page+1}/4',font=title,fill='#f2dca2')
    for k,row in enumerate(chunk):
        for j,view in enumerate(['Beauty','Front','Side','Back']):
            x=20+j*445;y=95+k*490
            im=Image.open(root/'Previews'/f"{row['asset']}_{view}.png").convert('RGB');im.thumbnail((430,430));canvas.paste(im,(x,y))
            draw.text((x+6,y+438),f'{names[page*4+k]} · {view}',font=font,fill='#f5e7d1')
    canvas.save(root/f'Previews/Turnarounds_{page+1}.jpg',quality=94)
print('14 beauty images / 56 turnarounds composed')
