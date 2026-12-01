using UnityEngine;
namespace Pragos.AILighting {
public static class SH27Estimator {
 public static void Estimate(Color32[] pixels,float[] sh) {
  System.Array.Clear(sh,0,27); int count=0; float[] basis=new float[9];
  for(int y=0;y<224;y+=4) for(int x=0;x<224;x+=4){
   float nx=2f*x/223-1, ny=2f*y/223-1, nz=Mathf.Sqrt(Mathf.Max(.05f,1-.5f*(nx*nx+ny*ny)));
   basis[0]=.282095f; basis[1]=.488603f*ny; basis[2]=.488603f*nz; basis[3]=.488603f*nx;
   basis[4]=1.092548f*nx*ny; basis[5]=1.092548f*ny*nz; basis[6]=.315392f*(3*nz*nz-1); basis[7]=1.092548f*nx*nz; basis[8]=.546274f*(nx*nx-ny*ny);
   Color32 p=pixels[y*224+x]; float r=Mathf.Pow(p.r/255f,2.2f),g=Mathf.Pow(p.g/255f,2.2f),b=Mathf.Pow(p.b/255f,2.2f);
   for(int k=0;k<9;k++){sh[k*3]+=r*basis[k];sh[k*3+1]+=g*basis[k];sh[k*3+2]+=b*basis[k];} count++;
  } for(int i=0;i<27;i++)sh[i]*=2*Mathf.PI/count;
 }
 public static float Lum(float[] s,int i)=>.2126f*s[i]+.7152f*s[i+1]+.0722f*s[i+2];
}
}
