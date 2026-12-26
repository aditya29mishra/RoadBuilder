"""Soft puff, dot, bar and glow used by dust, road tip and pickups (own work)."""
import numpy as np; from PIL import Image
O='Assets/Art/Smooth/Painted/Fx/'
def save(a,n): h,w=a.shape; im=np.full((h,w,4),255,np.uint8); im[...,3]=(np.clip(a,0,1)*255).astype(np.uint8); Image.fromarray(im).save(O+n)
n=96; y,x=np.mgrid[0:n,0:n]; x=(x-n/2+.5)/(n/2); y=(y-n/2+.5)/(n/2); r=np.hypot(x,y); a=np.zeros((n,n))
for cx,cy,s in ((0,0,.62),(-.34,.12,.42),(.33,.1,.44),(-.1,-.3,.4),(.2,-.26,.38),(.05,.34,.42)): a=np.maximum(a,np.clip((s-np.hypot(x-cx,y-cy))/.16,0,1))
save(a*.9,'puff.png'); save(np.clip((.94-r)/.05,0,1),'dot.png'); save(np.clip(1-r,0,1)**1.8,'glow.png')
w,h=128,32; Y,X=np.mgrid[0:h,0:w]; d=np.hypot(np.clip(np.abs(X-w/2+.5)-(w/2-h/2),0,None),Y-h/2+.5); save(np.clip(h/2-d,0,1),'bar.png')
