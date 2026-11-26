using UnityEngine;
using UnityEngine.SceneManagement;
using SertaoExploravelV2.Ecos;
namespace Angico.PixelWorld {
// Entry state belongs to the campaign, never to one of its visual worlds.
public static class UnifiedJourney {
 public static bool Active {get;private set;}
 public static int World {get;private set;}
 public static int IntroPending {get;private set;}=-1;
 public static bool JourneyFinished {get;private set;}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset(){Active=false;World=0;IntroPending=-1;JourneyFinished=false;}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] static void Install(){SceneManager.sceneLoaded-=Loaded;SceneManager.sceneLoaded+=Loaded;}
 public static void Enter(int world,bool fresh){Active=true;World=world;IntroPending=fresh?world:-1;JourneyFinished=false;}
 public static void Leave(){Active=false;IntroPending=-1;}
 public static void ConsumeVictory(){JourneyFinished=false;}
 public static void Acknowledge(){IntroPending=-1;}
 public static void Finish(){PlayerPrefs.SetInt("Angico.JourneyCompleted",1);PlayerPrefs.Save();JourneyFinished=true;Active=false;Time.timeScale=1;SceneManager.LoadScene(CampaignHub.OpeningScene);}
 static void Loaded(Scene scene,LoadSceneMode mode){
  if(scene.name==CampaignHub.OpeningScene){Active=false;new GameObject("Angico • interface comum").AddComponent<JourneyInterface>();return;}
  bool echo=scene.name=="TrilhasDoSertao"||scene.name=="CavernaDoEco"||scene.name=="ChuvaNoSertao"||scene.name=="NoiteDosEncantos"||scene.name=="EcosDoUmbuzeiro";
  bool relevant=echo||scene.name==CampaignHub.PixelScene||scene.name.StartsWith("Caatinga_");
  if(!relevant)return;
  if(echo&&Active){PlayerPrefs.SetString("Angico.EchoScene",scene.name);PlayerPrefs.Save();}
  new GameObject("Angico • interface comum").AddComponent<JourneyInterface>();
 }
 public static readonly string[] Titles={"Caminhos da Caatinga","A Batalha de Angico","Ecos do Sertão"};
 public static readonly string[][] Stories={
 new[]{"Você reparou no silêncio da trilha? Os seis marcos se apagaram. Até os bichos estão guardando as passagens.","E por onde eu começo, Seu Zé? Não vou deixar nosso povo sem caminho.","Traga três potes de água à fogueira. Depois procure a pedra dourada a nordeste: a cobra guarda o primeiro marco. Nos outros caminhos, observe os sinais antes de agir.","Água para o povoado, a cobra longe da trilha e o primeiro marco aceso. Entendi. Vou marcar no mapa tudo o que encontrar."},
 new[]{"Os marcos despertaram, mas as tropas fecharam o caminho de Angico. Nosso povo ainda não pode voltar para casa.","Então vou abrir essa passagem. A baladeira está pronta. O que me espera na trilha?","Pedras, poderes e caminhos que só se alcançam pulando. Reponha a munição nos sacos. Vença os guardiões para abrir novas rotas no mapa. E ajude o jumentinho se cruzar com ele.","Vou seguir uma trilha de cada vez, ajudar quem encontrar e chegar a Angico. Ninguém fica para trás."},
 new[]{"A água sumiu outra vez. Os guardas trancaram as cargas, mas os lacres vêm dos Ecos: o reflexo encantado deste lugar.","Eu vi esse reflexo… Lá eu tenho outra forma, mas continuo sendo eu. Posso alcançar os mecanismos pelo outro lado?","Pode. Cada reserva tem seu desafio nos Ecos e seus guardiões no sertão. Explore o bosque, a pedreira e o mirante. Ao recuperar as três primeiras, uma reserva escondida vai se revelar. Leve os quatro baldes ao poço; a gruta abrirá o portal.","Então vou observar os sinais de cada mecanismo, alternar entre os mundos e explorar os caminhos. Quando a água voltar ao poço, sigo a marca azul até a gruta. Vamos nessa!"}
 };
}
}
