using UnityEngine;
using UnityEngine.InputSystem;

namespace ComparacaoLowPoly {
public sealed class PlayerTrial : MonoBehaviour {
    public Transform humanoid, sphere, roll;
    public GameObject animationRoot;
    public AnimationClip walk, run, idle;
    public AnimationClip starhatJump, starhatHurt;
    public AnimationClip CurrentStarhatClip { get; private set; }
    public Camera view;
    public CharacterController body;
    Vector3 velocity;
    float phase, hopPhase, hopWeight, impact;
    Transform leftArm, rightArm, leftElbow, rightElbow, chest;
    Vector3 chestRest;
    Transform starhatHand, leftLeg, rightLeg;
    Transform starhatBody;
    Quaternion starhatBodyRest;
    public Transform LanternHand => pumpkin ? pumpkinHands[0] : starhatHand;
    readonly Transform[] pumpkinHands=new Transform[2];
    readonly Quaternion[] pumpkinHandsRest=new Quaternion[2];
    readonly Vector3[] pumpkinHandsAxis=new Vector3[2];
    public bool visualsOnly;
    public bool IsPumpkin => pumpkin;
    bool pumpkin;
    void Start() {
        foreach(var bone in animationRoot.GetComponentsInChildren<Transform>(true)) {
            switch(bone.name) {
                case "RightHand": starhatHand=bone; break;
                case "LeftUpperLeg": leftLeg=bone; break;
                case "RightUpperLeg": rightLeg=bone; break;
                case "LeftUpperArm": leftArm=bone; break;
                case "RightUpperArm": rightArm=bone; break;
                case "LeftLowerArm": leftElbow=bone; break;
                case "RightLowerArm": rightElbow=bone; break;
                case "UpperChest": chest=bone; chestRest=bone.localScale; break;
            }
        }
        starhatBody=animationRoot.transform.parent;starhatBodyRest=starhatBody.localRotation;
        foreach(var bone in sphere.GetComponentsInChildren<Transform>(true)){
            int index=bone.name=="Bone_017"?0:bone.name=="Bone_020"?1:-1;
            if(index<0)continue;
            pumpkinHands[index]=bone;
            pumpkinHandsRest[index]=bone.localRotation;
            pumpkinHandsAxis[index]=bone.parent.InverseTransformDirection(sphere.right);
        }
        if(visualsOnly)return;
        Select(false); view.transform.position = transform.position + new Vector3(3.5f,4.3f,-5.5f); }
    public void Select(bool value) {
        pumpkin=value;
        humanoid.gameObject.SetActive(!value); sphere.gameObject.SetActive(value);
        phase=0; hopPhase=0; hopWeight=0; impact=0; roll.localRotation=Quaternion.identity; roll.localPosition=Vector3.up*.65f;
    }
    void Update() {
        if(visualsOnly)return;
        var k=Keyboard.current; var p=Gamepad.current;
        if (k?.tabKey.wasPressedThisFrame==true || p?.selectButton.wasPressedThisFrame==true) Select(!pumpkin);
        if (k?.digit1Key.wasPressedThisFrame==true) Select(false);
        if (k?.digit2Key.wasPressedThisFrame==true) Select(true);
        if (k?.rKey.wasPressedThisFrame==true || transform.position.y<-4) {
            body.enabled=false; transform.position=new Vector3(0,.1f,0); body.enabled=true; velocity=Vector3.zero;
        }
        var input=p==null?Vector2.zero:p.leftStick.ReadValue();
        if(k!=null) input+=new Vector2((k.dKey.isPressed||k.rightArrowKey.isPressed?1:0)-(k.aKey.isPressed||k.leftArrowKey.isPressed?1:0),
          (k.wKey.isPressed||k.upArrowKey.isPressed?1:0)-(k.sKey.isPressed||k.downArrowKey.isPressed?1:0));
        input=Vector2.ClampMagnitude(input,1);
        bool fast=k?.leftShiftKey.isPressed==true || p?.rightShoulder.isPressed==true;
        var forward=Vector3.ProjectOnPlane(view.transform.forward,Vector3.up).normalized;
        var direction=forward*input.y+view.transform.right*input.x;
        float dt=Time.deltaTime; var target=direction*(fast?6:3.3f);
        var horizontal=Vector3.MoveTowards(new Vector3(velocity.x,0,velocity.z),target,22*dt);
        bool grounded=body.isGrounded;
        float vertical=grounded&&velocity.y<0?-2:velocity.y;
        if(grounded&&(k?.spaceKey.wasPressedThisFrame==true||p?.buttonSouth.wasPressedThisFrame==true)) vertical=6;
        velocity=horizontal+Vector3.up*(vertical-19*dt);
        var start=transform.position;
        body.Move(velocity*dt);
        if(!grounded&&body.isGrounded) impact=1;
        float distance=Vector3.ProjectOnPlane(transform.position-start,Vector3.up).magnitude;
        float speed=distance/Mathf.Max(dt,.0001f);
        if(direction.sqrMagnitude>.02f) {
            var facing=Quaternion.LookRotation(direction);
            humanoid.rotation=Quaternion.Slerp(humanoid.rotation,facing,15*dt);
            sphere.rotation=Quaternion.Slerp(sphere.rotation,facing,15*dt);
        }
        Animate(speed,fast,body.isGrounded,!grounded&&body.isGrounded,dt);
    }
    public void Animate(float speed,bool fast,bool grounded,bool landed,float dt,float hurt=0,float death=0,float airSpeed=0) {
        if(landed)impact=1;
        float stagger=hurt>0?Mathf.SmoothStep(0,1,Mathf.Clamp01(hurt*2.2f)):0;
        float fall=Mathf.SmoothStep(0,1,death);
        if(starhatBody)starhatBody.localRotation=starhatBodyRest;
        humanoid.localPosition=Vector3.zero;
        phase+=dt;
        if(pumpkin) {
            hopPhase=Mathf.Repeat(hopPhase+dt*Mathf.Lerp(2.3f,3.5f,Mathf.Clamp01(speed/6f)),1);
            hopWeight=Mathf.MoveTowards(hopWeight,grounded?Mathf.Clamp01(speed/.9f):0,6*dt);
            float floatHeight=.045f+Mathf.Sin(phase*4)*.025f;
            float hop=Mathf.Sin(Mathf.PI*hopPhase)*.14f*hopWeight;
            roll.localPosition=Vector3.up*(.65f+floatHeight+hop);
            impact=Mathf.MoveTowards(impact,0,6*dt);
            for(int i=0;i<pumpkinHands.Length;i++){
                if(!pumpkinHands[i])continue;
                float swing=Mathf.Sin(phase*3.5f+i*.65f)*2f;
                swing+=Mathf.Sin(hopPhase*2*Mathf.PI-.8f+i*.45f)*7f*hopWeight;
                pumpkinHands[i].localRotation=Quaternion.AngleAxis(swing+(i==0?27f:-22f)*stagger,pumpkinHandsAxis[i])*pumpkinHandsRest[i];
            }
            float pulse=speed<.15f?Mathf.Sin(phase*4)*.025f:0;
            float y=1+pulse-.20f*impact+(!grounded?.09f:0);
            y-=.30f*stagger+.32f*fall;
            sphere.localScale=new Vector3(1-(y-1)*.45f,y,1-(y-1)*.45f);
            roll.localRotation=Quaternion.Euler(0,0,26*stagger+55*fall);
        } else {
            var clip=death>0?idle:hurt>0&&starhatHurt?starhatHurt:!grounded&&starhatJump?starhatJump:!grounded||hurt>0||speed<.15f?idle:fast?run:walk;
            CurrentStarhatClip=clip;
            float sample=clip==starhatHurt&&starhatHurt?Mathf.Lerp(.7f,2.25f,1-hurt):
                clip==starhatJump&&starhatJump?Mathf.Lerp(.42f,2.3f,Mathf.InverseLerp(6,-7,airSpeed)):
                clip&&clip.length>0?Mathf.Repeat(phase,clip.length):0;
            if(chest)chest.localScale=chestRest;
            if(clip&&clip.length>0) clip.SampleAnimation(animationRoot,Mathf.Clamp(sample,0,clip.length));
            if(clip==idle) {
                float breath=Mathf.Sin(phase*2.65f);
                RelaxArm(leftArm,leftElbow,breath);
                RelaxArm(rightArm,rightElbow,breath);
                if(!grounded){
                    float lift=Mathf.Clamp(airSpeed,-6,6);
                    BendLeg(leftLeg,-28-lift*2);BendLeg(rightLeg,15+lift);
                }
                if(chest)chest.localScale=Vector3.Scale(chestRest,new Vector3(1+.009f*breath,1+.006f*breath,1+.018f*breath));
            }
            if(stagger>0&&fall<.05f&&!starhatHurt){
                ReactArm(leftArm,leftElbow,-1,stagger);
                ReactArm(rightArm,rightElbow,1,stagger);
                BendLeg(leftLeg,-18*stagger);BendLeg(rightLeg,13*stagger);
                humanoid.localPosition=-(humanoid.localRotation*Vector3.forward)*(.14f*stagger);
            }
            if(starhatBody)starhatBody.localRotation=starhatBodyRest*Quaternion.Euler((!grounded&&!starhatJump?-8:0)-(starhatHurt?0:22*stagger),0,-(starhatHurt?0:23*stagger)+83*fall);
        }
    }
    void ReactArm(Transform arm,Transform elbow,float side,float weight){
        if(!arm||!elbow)return;
        var direction=elbow.position-arm.position;
        var target=humanoid.TransformDirection(new Vector3(side*.64f,-.38f,.58f));
        arm.rotation=Quaternion.Slerp(arm.rotation,Quaternion.FromToRotation(direction,target)*arm.rotation,weight);
        if(elbow.childCount==0)return;
        var hand=elbow.GetChild(0).position-elbow.position;
        target=humanoid.TransformDirection(new Vector3(-side*.1f,.62f,.75f));
        elbow.rotation=Quaternion.Slerp(elbow.rotation,Quaternion.FromToRotation(hand,target)*elbow.rotation,weight*.9f);
    }
    void BendLeg(Transform leg,float angle){
        if(leg)leg.rotation=Quaternion.AngleAxis(angle,humanoid.right)*leg.rotation;
    }
    void RelaxArm(Transform arm,Transform elbow,float breath) {
        if(!arm||!elbow)return;
        var direction=elbow.position-arm.position;
        bool left=arm==leftArm;
        float outward=Vector3.Dot(direction,humanoid.right)<0?-1f:1f;
        Aim(arm,direction,new Vector3(outward*.28f,-1,-.025f+.012f*breath));
        var hand=elbow.Find(left?"LeftHand":"RightHand");
        if(!hand)return;
        Aim(elbow,hand.position-elbow.position,new Vector3(outward*.23f,-1,.055f+.012f*breath));
        var middle=hand.Find(left?"LeftMiddleProximal":"RightMiddleProximal");
        if(middle)Aim(hand,middle.position-hand.position,new Vector3(outward*.035f,-1,.045f+.02f*breath));
        foreach(Transform finger in hand){
            if(finger.name.Contains("Thumb")||finger.childCount==0)continue;
            var segment=finger.GetChild(0).position-finger.position;
            var towardPalm=humanoid.right*(-outward);
            var relaxed=Vector3.Slerp(segment.normalized,(Vector3.down+towardPalm*.38f).normalized,.45f);
            finger.rotation=Quaternion.FromToRotation(segment,relaxed)*finger.rotation;
        }
    }
    void Aim(Transform joint,Vector3 current,Vector3 target){
        if(current.sqrMagnitude>.000001f)
            joint.rotation=Quaternion.FromToRotation(current,humanoid.TransformDirection(target))*joint.rotation;
    }
    void LateUpdate() {
        if(visualsOnly)return;
        var target=transform.position+new Vector3(3.5f,4.3f,-5.5f);
        view.transform.position=Vector3.Lerp(view.transform.position,target,1-Mathf.Exp(-7*Time.deltaTime));
        view.transform.LookAt(transform.position+Vector3.up*.8f);
    }
    void OnGUI() {
        if(visualsOnly)return;
        GUI.Box(new Rect(12,12,480,74),pumpkin?"Pumpkin Buccaneer — esfera":"Starhat Adventurer — humanoide");
        GUI.Label(new Rect(24,36,450,22),"WASD / analógico · Shift / RB: correr · Espaço / A: pular");
        GUI.Label(new Rect(24,56,450,22),"1 / 2, Tab ou View: trocar personagem · R: voltar ao início");
    }
}
}
