using UnityEngine;

namespace SertaoExploravelV2 {
[DisallowMultipleComponent,RequireComponent(typeof(AudioSource))]
public sealed class SertaoMainPlaylist : MonoBehaviour {
    public AudioClip[] tracks;
    [Range(.1f,2)] public float crossfadeSeconds=.85f;
    AudioSource current, next;
    float volume, fadeElapsed, fadeDuration;
    int index;
    bool fading;
    public int TrackIndex=>index;
    public AudioSource CurrentSource=>current;
    void Start(){
        if(tracks==null||tracks.Length==0||!tracks[0])return;
        current=GetComponent<AudioSource>();
        volume=current.volume;
        next=gameObject.AddComponent<AudioSource>();
        next.playOnAwake=false;next.loop=false;next.spatialBlend=current.spatialBlend;
        next.outputAudioMixerGroup=current.outputAudioMixerGroup;next.priority=current.priority;
        next.ignoreListenerPause=current.ignoreListenerPause;
        current.loop=false;current.clip=tracks[0];current.Play();
    }
    void Update(){
        if(!current||tracks.Length<2||(AudioListener.pause&&!current.ignoreListenerPause))return;
        if(fading){
            fadeElapsed+=Time.unscaledDeltaTime;
            float t=Mathf.Clamp01(fadeElapsed/fadeDuration);
            current.volume=volume*Mathf.Cos(t*Mathf.PI*.5f);
            next.volume=volume*Mathf.Sin(t*Mathf.PI*.5f);
            if(t>=1){
                current.Stop();var outgoing=current;current=next;next=outgoing;
                index=(index+1)%tracks.Length;fading=false;
            }
            return;
        }
        float remaining=current.clip.length-current.time;
        if(current.isPlaying&&remaining>crossfadeSeconds)return;
        var incoming=tracks[(index+1)%tracks.Length];
        if(!incoming)return;
        next.clip=incoming;next.volume=0;next.Play();
        fadeElapsed=0;fadeDuration=current.isPlaying?Mathf.Clamp(remaining,.08f,crossfadeSeconds):.08f;fading=true;
    }
    void OnDestroy(){if(next)next.Stop();if(current)current.Stop();}
}
}
