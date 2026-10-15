using UnityEngine;
namespace Anjico.Caatinga {
 public sealed class CaatingaWeather:MonoBehaviour {
  public ParticleSystem rain;public AudioClip ambience;public bool rainy;AudioSource source;
  void Start(){if(rainy&&rain){var main=rain.main;main.cullingMode=ParticleSystemCullingMode.AlwaysSimulate;main.useUnscaledTime=true;rain.Play();}if(rainy&&ambience){source=gameObject.AddComponent<AudioSource>();source.clip=ambience;source.loop=true;source.spatialBlend=0;source.volume=.13f;source.Play();}}
  void LateUpdate(){if(rain&&Camera.main)rain.transform.position=Camera.main.transform.position+new Vector3(0,9,10);if(source){var l=FindFirstObjectByType<CaatingaLevel>();source.volume=Mathf.MoveTowards(source.volume,l&&l.DialogueOpen?.04f:Time.timeScale==0?.065f:.13f,Time.unscaledDeltaTime*.4f);}}
 }
}
