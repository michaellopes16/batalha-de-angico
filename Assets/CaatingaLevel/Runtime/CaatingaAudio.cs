using UnityEngine;
namespace Anjico.Caatinga
{
    public sealed class CaatingaAudio : MonoBehaviour
    {
        public CajuController2D player;
        public AudioClip music, star, heal, checkpoint, victory, jump, airJump, damage, landing, attack, ranged, enemyDeath, dash, wallScrape;
        [Range(0,1)] public float musicVolume=.28f;
        [Range(0,1)] public float effectsVolume=.50f;
        public AudioSource musicSource, effectsSource, wallSource, nextMusicSource;
        public AudioClip battleMusic,bossWave,bossShot;
        float transition; bool transitioning; AudioClip requested; float bossSfxUntil;
        public string CurrentTrack=>requested?requested.name:music?music.name:"";
        public int TrackChanges {get;private set;}
        bool wasGrounded;
        bool complete;
        public int EffectCount { get; private set; }
        void Awake()
        {
            musicSource=gameObject.AddComponent<AudioSource>();
            effectsSource=gameObject.AddComponent<AudioSource>();
            wallSource=gameObject.AddComponent<AudioSource>();
            nextMusicSource=gameObject.AddComponent<AudioSource>();
            foreach(var s in new[]{musicSource,effectsSource,wallSource,nextMusicSource}) { s.playOnAwake=false; s.spatialBlend=0; s.dopplerLevel=0; }
            musicSource.clip=music;musicSource.loop=true;musicSource.volume=musicVolume;musicSource.priority=64;
            nextMusicSource.loop=true;nextMusicSource.volume=0;nextMusicSource.priority=64;
            effectsSource.volume=effectsVolume;effectsSource.priority=32;
            wallSource.clip=wallScrape;wallSource.loop=true;wallSource.volume=0;
        }
        void Start()
        {
            if(music) musicSource.Play();
            player.onJump.AddListener(Jump);
            player.onDash.AddListener(()=>Play(dash,.65f));
            player.onAttackImpact.AddListener(()=>Play(attack,.65f));
            player.onRangedShot.AddListener(()=>Play(ranged,.7f));
            wasGrounded=player.IsGrounded;
        }
        void Update()
        {
            if(!player) return;
            var level=GetComponent<CaatingaLevel>();bool talking=level&&level.DialogueOpen;
            bool sliding=Time.timeScale>0&&!talking&&player.IsWallSliding && player.enabled && !complete;
            if(sliding && !wallSource.isPlaying) wallSource.Play();
            wallSource.volume=Mathf.MoveTowards(wallSource.volume,sliding?effectsVolume*.30f:0,Time.deltaTime*2);
            if(!sliding && wallSource.volume<=.001f && wallSource.isPlaying) wallSource.Stop();
            if(Time.timeScale>0&&!talking&&player.IsGrounded && !wasGrounded) Play(landing,.35f);
            wasGrounded=player.IsGrounded;
            float target=complete?musicVolume*.35f:talking?musicVolume*.30f:Time.timeScale==0?musicVolume*.5f:musicVolume;
            if(transitioning){transition=Mathf.MoveTowards(transition,1,Time.unscaledDeltaTime/1.4f);musicSource.volume=target*(1-transition);nextMusicSource.volume=target*transition;if(transition>=1){musicSource.Stop();var old=musicSource;musicSource=nextMusicSource;nextMusicSource=old;nextMusicSource.clip=null;transitioning=false;}}
            else musicSource.volume=Mathf.MoveTowards(musicSource.volume,target,Time.unscaledDeltaTime*.4f);
        }
        void Jump() { Play(player.allowDoubleJump && !player.CanDoubleJump?airJump:jump,.55f); }
        public void Play(AudioClip clip,float volume=1) { if(clip && effectsSource) { effectsSource.PlayOneShot(clip,volume);EffectCount++; } }
        public void Battle(bool active){SwitchMusic(active&&battleMusic?battleMusic:music);}
        public void SwitchMusic(AudioClip clip){if(!clip||clip==requested||(!requested&&clip==musicSource.clip))return;if(transitioning){musicSource.Stop();var old=musicSource;musicSource=nextMusicSource;nextMusicSource=old;}requested=clip;nextMusicSource.clip=clip;nextMusicSource.volume=0;nextMusicSource.Play();transition=0;transitioning=true;TrackChanges++;}
        public void BossAttack(bool shot){if(Time.time<bossSfxUntil)return;bossSfxUntil=Time.time+.1f;Play(shot?bossShot:bossWave,.7f);}
        public void Collect(bool life) { Play(life?heal:star,.75f); }
        public void Hit() { Play(damage,.6f); }
        public void Rest() { Play(checkpoint,.75f); }
        public void Win() { complete=true;Play(victory,.85f); }
        public void EnemyDied() { Angico.PixelWorld.JourneyCues.Play(Angico.PixelWorld.JourneyCues.Cue.EnemyDefeated,transform.position); }
    }
}
