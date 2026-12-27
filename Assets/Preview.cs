#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
using UnityEngine;
public partial class Game {
    bool preview = System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-portfolioPreview")>=0;
    RenderTexture target;
    int shotIndex;
    float nextShot=.55f;
    bool enter;
    void PreviewInput(){
        if(!preview)return;
        if(enter){if(shotIndex==1)Click(new Vector2(180,412));else Click(new Vector2(180,575)); enter=false;}
    }
    void StartCapture(){
        if(!preview || Time.time<nextShot)return;
        Debug.Log("Rendering "+Screen.width+" "+Screen.height+" "+Screen.safeArea);
        target=RenderTexture.GetTemporary(Screen.width,Screen.height,24);
        RenderTexture.active=target;
        GL.Clear(true,true,Color.black);
        GL.PushMatrix();
        GL.LoadPixelMatrix(0,Screen.width,Screen.height,0);
    }
    void EndCapture(){
        if(!target)return;
        var shot=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
        shot.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);
        shot.Apply();
        GL.PopMatrix();
        RenderTexture.active=null;
        RenderTexture.ReleaseTemporary(target);
        target=null;
        System.IO.File.WriteAllBytes(Application.dataPath+"/../../"+Application.productName+(shotIndex==0?"-menu":shotIndex==1?"":"-extra")+".png",shot.EncodeToPNG());
        Destroy(shot);
        if(shotIndex++<2){enter=true;nextShot=Time.time+.83f;return;}
        preview=false;
        Application.Quit();
    }
}
#endif



