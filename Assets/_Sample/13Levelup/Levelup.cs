using UnityEngine;
using UnityEngine.VFX;
using System.Collections;

//레벨업 효과
//레벨업 애니메이션 포즈, 레벨업 글로우 메터리얼 교체
public class Levelup : MonoBehaviour
{
    #region Variables
    private Animator animator;

    private bool isLevelup = false;

    public VisualEffect levelup;

    public Renderer bodyRenderer;
    public Material levelupGlow;
    private Material originalMaterial;

    //애니메이션 Parameters Hash
    readonly int m_HashLevelup = Animator.StringToHash("Levelup");
    #endregion

    #region Unity Event Method
    private void Awake()
    {
        animator = this.GetComponent<Animator>();
    }

    private void Start()
    {
        //초기화
        isLevelup = false;
        originalMaterial = bodyRenderer.material;
    }

    private void Update()
    {
        //마우스 우클릭시 레벨업 효과 실행
        if(Input.GetMouseButtonDown(1) && isLevelup == false)
        {
            StartCoroutine(LevelupEffect());
        }
    }
    #endregion

    #region Custom Method
    IEnumerator LevelupEffect()
    {
        isLevelup = true;

        //애니메이션
        animator.SetTrigger(m_HashLevelup);

        //vfx 이펙트 시작
        levelup.gameObject.SetActive(true);
        yield return new WaitForSeconds(0.2f);
        //캐릭터 글로우 이펙트 시작
        bodyRenderer.material = levelupGlow;

        yield return new WaitForSeconds(0.5f);
        //캐릭터 글로우 이펙트 끝
        bodyRenderer.material = originalMaterial;

        yield return new WaitForSeconds(2f);

        //vfx 이펙트 끝
        levelup.gameObject.SetActive(false);
        isLevelup = false;
    }
    #endregion


}
