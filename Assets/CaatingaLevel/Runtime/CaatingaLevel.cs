using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Anjico.Caatinga
{
    public sealed class CaatingaLevel : MonoBehaviour
    {
        public CajuController2D player;
        public CaatingaAudio audio;
        public CaatingaHud hud;
        public CaatingaEndScreen endScreen;
        public int coins, lives=3, powerUps=2;
        public CaatingaEnemy finalGuardian;public bool CanFinish=>(!finalGuardian||finalGuardian.Dead)&&(!GetComponent<CaatingaGauntlet>()||GetComponent<CaatingaGauntlet>().Cleared);
        public string nextScene;
        [TextArea] public string introduction="TRILHA DO ANJICO\nSiga para leste • recolha as estrelas • encontre a capela";
        static string carryScene;static int carryCoins,carryLives,carryPower,carryStones,carrySpirit;
        bool respawning;
        public Text status, message;
        public int totalRelics;
        public Vector3 checkpoint;
        public int health = 5;
        public int collected;
        float invulnerableUntil;
        float messageUntil;
        bool finished;
        public bool Finished => finished || respawning;
        public bool Dying => respawning;
        public bool DialogueOpen=>GetComponent<CaatingaDialogue>()&&GetComponent<CaatingaDialogue>().IsOpen;
        void Start()
        {
            if(carryScene==SceneManager.GetActiveScene().name) { coins=carryCoins;lives=carryLives;powerUps=carryPower;player.stones=Mathf.Clamp(carryStones,0,player.maxStones);var spirit=GetComponent<CaatingaSpirit>();if(spirit)spirit.charges=carrySpirit; }
            carryScene=null;
            player.onEmptyShot.AddListener(()=>Show("SEM PEDRAS\nRecolha um saco de pedras ou alcance um ponto de descanso",2.5f));
            player.onAttackImpact.AddListener(Melee);
            player.onSuperpowerStarted.AddListener(() => { if(powerUps>0) powerUps--; });
            player.superpowerCharges=powerUps;
            UpdateHud();
            Show(introduction, 6);
        }
        void Update()
        {
            CaatingaAdventureMemory.Tick(this);if(DialogueOpen||(endScreen&&endScreen.IsOpen))return;
            if (player.transform.position.y < -7 && !Finished) Respawn();
            if (message && Time.time > messageUntil && !finished) { message.text = ""; message.transform.parent.GetComponent<Image>().enabled=false; }
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame) SceneManager.LoadScene(SceneManager.GetActiveScene().name);
#else
            if (Input.GetKeyDown(KeyCode.R)) SceneManager.LoadScene(SceneManager.GetActiveScene().name);
#endif
        }
        void Melee()
        {
            if(Finished) return;
            Physics2D.SyncTransforms();
            Vector2 p = player.transform.position;
            var sr = player.spriteRenderer;
            float dir = sr && sr.flipX ? -1 : 1;
            foreach (var c in Physics2D.OverlapCircleAll(p + new Vector2(dir * .85f, .7f), 1.1f))
            {
                foreach(var target in c.GetComponentsInParent<MonoBehaviour>())if(target is ICajuDamageable2D damageable){damageable.ReceberDano(player.IsSuperpowerActive ? player.superpowerDamageMultiplier : 1,Vector2.right*dir);break;}
            }
        }
        public void Collect(bool heal)
        {
            if (finished) return;
            if (heal) health = Mathf.Min(5, health + 1);
            else collected++;
            if(audio) audio.Collect(heal);
            UpdateHud();
        }
        public void Hit(Vector2 from)
        {
            if (Finished || Time.time < invulnerableUntil || (player.IsSuperpowerActive && player.superpowerInvulnerability)) return;
            invulnerableUntil = Time.time + 1.2f;
            var mount=FindFirstObjectByType<CaatingaDonkey>();if(mount&&mount.AbsorbHit(from)){if(audio)audio.Hit();UpdateHud();return;}
            health--;
            if(audio) audio.Hit();
            player.ReceberDano(new Vector2(player.transform.position.x < from.x ? -4 : 4, 3));
            if (health <= 0) Respawn();
            UpdateHud();
        }
        public void Respawn()
        {
            if(respawning || finished) return;
            StartCoroutine(DeathAndRespawn());
        }
        IEnumerator DeathAndRespawn()
        {
            respawning=true;health=0;var spirit=GetComponent<CaatingaSpirit>();if(spirit)spirit.End();player.Morrer();
            var body=player.GetComponent<Rigidbody2D>();body.velocity=Vector2.zero;body.bodyType=RigidbodyType2D.Kinematic;
            var collider=player.GetComponent<BoxCollider2D>();collider.enabled=false;
            if(player.transform.position.y < -6) player.transform.position=checkpoint;
            yield return new WaitForSeconds(player.DeathDuration+.15f);
            lives--;
            if(lives<=0)
            {
                health=0;finished=true;player.enabled=false;
                player.GetComponent<Rigidbody2D>().velocity=Vector2.zero;
                if(endScreen)endScreen.Show(CaatingaEndScreen.Mode.GameOver);else Show("FIM DA TRILHA\nSuas vidas acabaram • R para tentar novamente",99999);
                UpdateHud();respawning=false;yield break;
            }
            health = 5;
            invulnerableUntil = Time.time + 2;
            player.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
            player.transform.position = checkpoint;
            player.Reviver();collider.enabled=true;body.bodyType=RigidbodyType2D.Dynamic;
            UpdateHud();
            Show("De volta ao último ponto de descanso", 2.5f);
            respawning=false;
        }
        public void CollectCoin(){if(Finished)return;coins++;if(audio)audio.Collect(false);UpdateHud();}
        public void CollectPower(){if(Finished)return;powerUps++;player.superpowerCharges=powerUps;if(audio)audio.Rest();Show("FORÇA DO SERTÃO\nU ativa o poder. Durante o poder, U solta uma onda de choque!",3);UpdateHud();}
        public void Checkpoint(Vector3 point)
        {
            checkpoint = point;
            if(audio) audio.Rest();
            health = 5;player.ReloadStones(player.maxStones);
            UpdateHud();
            Show("PONTO DE DESCANSO\nVida restaurada • bolsa de pedras cheia", 3);
        }
        public bool CollectStones(int amount)
        {
            if(Finished)return false;
            int added=player.ReloadStones(amount);if(added==0)return false;
            if(audio)audio.Collect(false);
            Show("BOLSA DE PEDRAS\n+"+added+" pedras • "+player.stones+" / "+player.maxStones,2.5f);return true;
        }
        public void Finish()
        {
            if(Finished||!CanFinish)return;
            CaatingaAdventureMemory.Record(this);CaatingaProgress.Finish(SceneManager.GetActiveScene().name);finished=true;StartCoroutine(CelebrateAndContinue());
        }
        IEnumerator CelebrateAndContinue()
        {
            if(audio)audio.Win();
            player.CelebrateFinish();
            var body=player.GetComponent<Rigidbody2D>();body.velocity=Vector2.zero;body.bodyType=RigidbodyType2D.Kinematic;
            Show(string.IsNullOrEmpty(nextScene)?"AVENTURA CONCLUÍDA!\nCaju venceu os perigos do sertão! • R para jogar novamente":"TRILHA CONCLUÍDA!\nCaju celebra! • A próxima aventura espera por você",99999);
            yield return new WaitForSeconds(player.CelebrationDuration+1.2f);
            if(string.IsNullOrEmpty(nextScene)&&SceneManager.GetActiveScene().name==CaatingaProgress.Angico){CaatingaAdventureMemory.Complete(this);yield break;}
            if(endScreen){endScreen.Show(string.IsNullOrEmpty(nextScene)?CaatingaEndScreen.Mode.Victory:CaatingaEndScreen.Mode.NextLevel);yield break;}
            if(string.IsNullOrEmpty(nextScene))yield break;
            LoadNextLevel();
        }
        public void LoadNextLevel(){
            CaatingaAdventureMemory.Record(this);Time.timeScale=1;
            var mount=FindFirstObjectByType<CaatingaDonkey>();CaatingaMountTravel.Prepare(nextScene,mount&&mount.Mounted);
            carryScene=nextScene;carryCoins=coins;carryLives=lives;carryPower=powerUps;carryStones=player.stones;var spirit=GetComponent<CaatingaSpirit>();carrySpirit=spirit?spirit.charges:0;
            if(System.Array.IndexOf(CaatingaCampaign.Scenes,nextScene)>=0)SceneManager.LoadScene(CaatingaProgress.Map);else SceneManager.LoadScene(nextScene);
        }
        public void Show(string text, float seconds)
        {
            text=CaatingaControls.Hint(text);if(hud) hud.Show(text,seconds);
            if (message) { message.text = text; message.transform.parent.GetComponent<Image>().enabled=true; }
            messageUntil = Time.time + seconds;
        }
        void UpdateHud()
        {
            if (status) status.text = "TRILHA DO ANJICO     VIDA " + health + "/5     ESTRELAS " + collected + "/" + totalRelics;
        }
    }
}



