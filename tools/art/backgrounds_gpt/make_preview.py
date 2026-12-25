#!/usr/bin/env python3
"""One-file moving preview of the built worlds with the green car.
uv run --with pillow tools/art/backgrounds_gpt/make_preview.py <out.html> <world> [<world> ...]"""
import base64, io, json, os, sys
from PIL import Image
def uri(im, q=88):
    b = io.BytesIO(); im.save(b, "WEBP", quality=q, method=5); return "data:image/webp;base64," + base64.b64encode(b.getvalue()).decode()
Q = .75    # pictures are stored a little smaller to keep the file light; the page draws them at full size
worlds = {}
for w in sys.argv[2:]:
    L = f"Docs/incoming-art/backgrounds-gpt/{w}_layers/"; info = json.load(open(L + "layers.json")); e = {"info": info, "img": {}, "size": {}}
    for k in ["sky","sun","cloud_a","cloud_b","cloud_c","cloud_d","far","mid","near"]:
        if not os.path.exists(L + k + ".png") or (k == "sun" and not info["disc"]): continue
        i = Image.open(L + k + ".png"); e["size"][k] = i.size
        if i.width > 10: i = i.resize((round(i.width*Q), round(i.height*Q)), Image.LANCZOS)
        e["img"][k] = uri(i, 84)
    worlds[w] = e
car = Image.open("Assets/Art/Smooth/Vehicles5/previews/vehicle-car.png").convert("RGBA")
car = car.crop(car.getchannel("A").point(lambda v: 255 if v > 127 else 0).getbbox()); car = car.resize((440, round(car.height*440/car.width)), Image.LANCZOS)
carsrc = uri(car, 92)
html = """<!DOCTYPE html><html lang="en"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>Parallax preview</title>
<style>body{margin:0;background:#15181d;color:#e8eaed;font:16px system-ui;padding:12px}canvas{display:block;width:100%;border-radius:10px}
.r{display:flex;flex-wrap:wrap;gap:8px;margin-top:12px;align-items:center}button{font:inherit;min-height:44px;padding:0 16px;border-radius:8px;border:1px solid #4a515c;background:#262b33;color:#e8eaed;cursor:pointer}
button[aria-pressed=true]{background:#2f6f43;border-color:#4fae6d}button:focus-visible{outline:3px solid #8ec5ff}</style>
<canvas id="c" width="1536" height="768" role="img" aria-label="Car driving in front of the moving background"></canvas><div id="w" class="r"></div><div id="b" class="r"></div>
<script>
const DATA=__SRC__,CAR=__CAR__;
const V=768,W=1536,c=document.getElementById('c'),g=c.getContext('2d');let I={},S={},F={};const car=new Image();car.src=CAR;
// y = top of the layer on a 768 px high view; scroll = the game's camera-relative speeds
const LAY=[['Far','far',.2],['Middle','mid',.4],['Front ground','near',.8]];
const CL=[['cloud_a',150,40,.62],['cloud_c',900,150,.6],['cloud_d',1420,60,.6],['cloud_b',2050,120,.62]];
const on={Clouds:1,Far:1,Middle:1,'Front ground':1,'Road and car':1};let speed=430,x=0,last=0;
const road=u=>470+26*Math.sin(u/620)+14*Math.sin(u/270+1);
function draw(){
 if(!I.sky)return;if(S.sky[0]<10)g.drawImage(I.sky,0,0,W,V);else g.drawImage(I.sky,0,0,S.sky[0]*V/S.sky[1],V);
 if(I.sun){const z=F.disc=='sun'?300:150;g.drawImage(I.sun,W*.8-z/2,V*.2-z/2,z,z)}
 if(on.Clouds)for(const[k,ox,y,s]of CL){if(!I[k])continue;const P=2700,w=S[k][0]*s;let q=((ox-x*.08)%P+P)%P;if(q>W)q-=P;if(q>-w)g.drawImage(I[k],q,y,w,S[k][1]*s)}
 for(const[n,k,s]of LAY)if(on[n]){const w=S[k][0],y=F[k];let q=-((x*s)%w);for(;q<W;q+=w){g.drawImage(I[k],q,y,w+1,724);g.drawImage(I[k],0,I[k].height-2,I[k].width,1,q,y+723,w+1,140)}}
 if(on['Road and car']){const path=(o)=>{for(let i=0;i<=W;i+=8)g.lineTo(i,road(x+i)+o)};
  g.fillStyle='#464b57';g.beginPath();path(0);for(let i=W;i>=0;i-=8)g.lineTo(i,road(x+i)+76);g.fill();
  g.strokeStyle='#747b88';g.lineWidth=8;g.beginPath();path(4);g.stroke();
  g.strokeStyle='#e1dac8';g.lineWidth=5;g.setLineDash([44,66]);g.lineDashOffset=x%110;g.beginPath();path(25);g.stroke();g.setLineDash([]);
  const cx=560,cw=172,ch=cw*car.height/car.width,a=road(x+cx-55),b=road(x+cx+55);
  g.save();g.translate(cx,(a+b)/2);g.rotate(Math.atan2(b-a,110));g.drawImage(car,-cw/2,-ch+2,cw,ch);g.restore()}}
function tick(t){const d=Math.min(.05,(t-last)/1000||0);last=t;x+=speed*d;draw();requestAnimationFrame(tick)}
const B=document.getElementById('b');
function btn(t,f,p){const e=document.createElement('button');e.textContent=t;if(p!==undefined)e.setAttribute('aria-pressed',p);e.onclick=()=>f(e);B.append(e);return e}
btn('Pause',e=>{speed=speed?0:430;e.textContent=speed?'Pause':'Play'});btn('Slow / fast',()=>{speed=speed>500?200:speed>300?800:430});
for(const n in on)btn(n,e=>{on[n]^=1;e.setAttribute('aria-pressed',!!on[n])},true);
const cache={},WB=document.getElementById('w');
function load(n){return cache[n]??=Promise.all(Object.entries(DATA[n].img).map(([k,s])=>new Promise(r=>{const i=new Image();i.onload=()=>r([k,i]);i.src=s}))).then(Object.fromEntries)}
async function show(n){const m=await load(n);I=m;S=DATA[n].size;F=DATA[n].info;for(const e of WB.children)e.setAttribute('aria-pressed',e.dataset.w==n)}
for(const n in DATA){const e=document.createElement('button');e.dataset.w=n;e.textContent=n.split('-').map(t=>t[0].toUpperCase()+t.slice(1)).join(' ');e.onclick=()=>show(n);WB.append(e)}
show(Object.keys(DATA)[0]).then(()=>requestAnimationFrame(tick));window.show=show;
window.at=v=>{speed=0;x=v;draw()};
</script></html>"""
out = sys.argv[1]; open(out, "w").write(html.replace("__SRC__", json.dumps(worlds)).replace("__CAR__", json.dumps(carsrc))); print(out, os.path.getsize(out) // 1024, "KB,", len(worlds), "worlds")
