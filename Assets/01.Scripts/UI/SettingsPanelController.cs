using UnityEngine;

/// <summary>
/// 설정 패널을 관리하는 컨트롤러.
/// </summary>
public class SettingsPanelController : PanelController
{
    /// <summary>
    /// '뒤로가기' 버튼을 눌렀을 때 패널을 닫음.
    /// </summary>
    public override void OnClickBackButton()
    {
        base.OnClickBackButton(); // 부모 클래스의 HidePanel() 호출하여 패널 비활성화
    }

    
    
    
    // 그냥 AudioManager에서 UserInformation으로.
    public void OnSFXToggleValueChanged(bool value)
    {
        
    }

    public void OnBGMToggleValueChanged(bool value)
    {
        
    }
}