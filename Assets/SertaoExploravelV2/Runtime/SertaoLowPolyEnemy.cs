using UnityEngine;

namespace SertaoExploravelV2 {
public sealed class SertaoLowPolyEnemy : MonoBehaviour {
    public SertaoV2Explorer player;
    public Transform visual;
    public LineRenderer warning;
    public bool airborne, armadillo, specter;
    public enum AttackKind { Dash, Sting, Venom, Vortex, Curse, RockThrow }
    public AttackKind attack;
    public Material venomMaterial, stoneMaterial;
    [Min(.2f)] public float visualScale=1;
    bool Ranged=>attack==AttackKind.Venom||attack==AttackKind.RockThrow;
    bool AreaAttack=>attack==AttackKind.Vortex||attack==AttackKind.Curse;
    enum State { Patrol, Warning, Attack, Recover }
    State state;
    Vector3 home, heading;
    float timer, phase, altitude;
    bool hit;
    void Start(){home=transform.position; altitude=specter?.48f:airborne?1.18f:0;phase=Mathf.Abs(home.x+home.z);}
    void Update(){
        if(!player||!visual)return;
        float dt=Time.deltaTime; phase+=dt; timer-=dt;
        Vector3 difference=player.transform.position-transform.position;
        Vector3 flat=Vector3.ProjectOnPlane(difference,Vector3.up);
        switch(state){
            case State.Patrol:
                if(!player.InDialogue&&!player.IsDown&&flat.magnitude<(Ranged?9:6)&&Mathf.Abs(difference.y)<2&&flat.sqrMagnitude>.001f){
                    heading=flat.normalized; transform.rotation=Quaternion.LookRotation(heading);
                    state=State.Warning;timer=attack==AttackKind.Sting?.5f:.78f;hit=false;
                    ShowWarning();
                }else{
                    var target=home+Vector3.right*(Mathf.Sin(phase*.85f)*1.45f);
                    var offset=Vector3.ProjectOnPlane(target-transform.position,Vector3.up);
                    if(offset.sqrMagnitude>.003f){
                        transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(offset),dt*7);
                        Move(Vector3.ClampMagnitude(offset,1.2f*dt));
                    }
                }
                break;
            case State.Warning:
                if(timer<=0){state=State.Attack;timer=attack==AttackKind.Vortex?1.35f:attack==AttackKind.Curse?.30f:airborne?.48f:.40f;if(!AreaAttack)warning.enabled=false;}
                break;
            case State.Attack:
                if(Ranged){FireProjectile();Recover(1.65f);break;}
                if(AreaAttack){
                    float range=attack==AttackKind.Vortex?4.2f:3.1f;
                    if(flat.magnitude<range&&Mathf.Abs(difference.y)<1.7f){
                        if(attack==AttackKind.Vortex){
                            player.Pull(transform.position);
                            if(!hit&&flat.magnitude<.95f){hit=true;player.Hit();}
                        }else if(!hit){hit=true;player.Curse();}
                    }
                    if(timer<=0)Recover(1.9f);
                    break;
                }
                bool moved=Move(heading*(attack==AttackKind.Sting?9.5f:airborne?8f:10f)*dt);
                var delta=player.transform.position-transform.position;
                if(!hit&&Mathf.Abs(delta.y)<1.55f&&Vector3.ProjectOnPlane(delta,Vector3.up).sqrMagnitude<(attack==AttackKind.Sting?.65f:1.05f)){hit=true;player.Hit();}
                if(timer<=0||!moved)Recover(1.1f);
                break;
            case State.Recover:
                if(timer<=0)state=State.Patrol;
                break;
        }
        float bob=airborne?.13f*Mathf.Sin(phase*8):.11f*Mathf.Abs(Mathf.Sin(phase*5));
        float attackLift=airborne&&state==State.Attack?-.62f*Mathf.Sin(Mathf.PI*Mathf.Clamp01(timer/.48f)):0;
        visual.localPosition=Vector3.up*(altitude+bob+attackLift);
        float squash=state==State.Warning?.87f:state==State.Attack&&!airborne?.91f:1;
        visual.localScale=Vector3.Lerp(visual.localScale,new Vector3(1+(1-squash)*.5f,squash,1+(1-squash)*.5f)*visualScale,dt*13);
        visual.localRotation=Quaternion.Euler(state==State.Attack?(armadillo?phase*780:attack==AttackKind.Sting?52:airborne?24:9):0,0,Mathf.Sin(phase*5)*(airborne?7:3));
    }
    void Recover(float seconds){state=State.Recover;timer=seconds;if(warning)warning.enabled=false;}
    void ShowWarning(){
        if(!warning)return;
        warning.enabled=true;warning.loop=AreaAttack;warning.positionCount=AreaAttack?36:2;
        if(AreaAttack){
            float radius=attack==AttackKind.Vortex?4.2f:3.1f;
            for(int i=0;i<36;i++){
                float a=i*Mathf.PI*2/36;
                warning.SetPosition(i,transform.position+new Vector3(Mathf.Cos(a)*radius,.14f,Mathf.Sin(a)*radius));
            }
        }else{
            float distance=Ranged?9:4.5f;
            warning.SetPosition(0,transform.position+Vector3.up*.14f);
            warning.SetPosition(1,transform.position+heading*distance+Vector3.up*.14f);
        }
    }
    void FireProjectile(){
        bool stone=attack==AttackKind.RockThrow;
        var origin=transform.position+Vector3.up*(stone?.84f:.57f)+heading*.65f;
        var direction=(heading+Vector3.up*(stone?.23f:.025f)).normalized;
        var g=GameObject.CreatePrimitive(stone?PrimitiveType.Cube:PrimitiveType.Sphere);g.name=stone?"Pedra lançada":"Gota de veneno";g.transform.position=origin;g.transform.localScale=Vector3.one*(stone?.28f:.32f);
        var collider=g.GetComponent<Collider>();collider.enabled=false;Destroy(collider);
        var material=stone?stoneMaterial:venomMaterial;
        if(material)g.GetComponent<MeshRenderer>().sharedMaterial=material;
        var bolt=g.AddComponent<SertaoVenomBolt>();bolt.target=player;bolt.velocity=direction*(stone?11f:9.5f);bolt.stone=stone;
    }
    bool Move(Vector3 offset){
        if(offset.sqrMagnitude<.0000001f)return true;
        if(Physics.SphereCast(transform.position+Vector3.up*(.5f+altitude),.24f,offset.normalized,out _,offset.magnitude,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))return false;
        var next=transform.position+offset;
        if(!Physics.Raycast(next+Vector3.up*1.2f,Vector3.down,out var floor,2.6f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)||floor.normal.y<.55f||Mathf.Abs(floor.point.y-transform.position.y)>.65f)return false;
        transform.position=floor.point;return true;
    }
}
}
