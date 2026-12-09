using UnityEngine;

namespace WitchGarden
{
    [RequireComponent(typeof(CharacterController))]
    public class WitchGardenPlayer : MonoBehaviour
    {
        public Camera View;
        public int Progress;
        CharacterController controller;
        float pitch, fall;
        string hint;
        Font font;
        void Start()
        {
            controller = GetComponent<CharacterController>();
            font = Font.CreateDynamicFontFromOSFont(new[] { "Microsoft YaHei", "SimHei", "Arial" }, 18);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape)) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
            if (Cursor.lockState != CursorLockMode.Locked)
            {
                if (Input.GetMouseButtonDown(0)) { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
                return;
            }
            transform.Rotate(0, Input.GetAxis("Mouse X") * 2, 0);
            pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * 2, -75, 75);
            View.transform.localEulerAngles = new Vector3(pitch, 0, 0);
            Vector3 move = Vector3.ClampMagnitude(transform.right * Input.GetAxisRaw("Horizontal") + transform.forward * Input.GetAxisRaw("Vertical"), 1);
            fall = controller.isGrounded ? -2 : fall - 18 * Time.deltaTime;
            controller.Move((move * (Input.GetKey(KeyCode.LeftShift) ? 6 : 3.6f) + Vector3.up * fall) * Time.deltaTime);
            if (transform.position.y < -12) { controller.enabled = false; transform.position = new Vector3(0, 1, -10); controller.enabled = true; fall = 0; }
            hint = "走近发光装置，探索这座花园";
            if (Physics.Raycast(View.ViewportPointToRay(new Vector3(.5f, .5f)), out RaycastHit hit, 4))
            {
                var target = hit.collider.GetComponentInParent<WitchGardenInteractable>();
                if (target != null)
                {
                    hint = "[E] " + target.Prompt;
                    if (Input.GetKeyDown(KeyCode.E)) target.Use(this);
                }
            }
        }
        void OnGUI()
        {
            GUI.skin.font = font;
            GUI.Box(new Rect(22, 22, 360, 106), "");
            GUI.Label(new Rect(40, 34, 330, 28), "星露庭院  /  见习魔女的初次来访");
            GUI.Label(new Rect(40, 64, 330, 26), "WASD 移动 · 鼠标观察 · E 交互");
            GUI.Label(new Rect(40, 91, 330, 26), "Shift 加速 · Esc 释放鼠标");
            GUI.Label(new Rect(Screen.width / 2 - 5, Screen.height / 2 - 12, 24, 24), "+");
            var style = new GUIStyle(GUI.skin.box) { fontSize = 18, alignment = TextAnchor.MiddleCenter };
            GUI.Box(new Rect(Screen.width / 2 - 260, Screen.height - 90, 520, 48), hint, style);
            GUI.Label(new Rect(Screen.width - 270, 30, 260, 26), "花园探索  " + Progress + " / 3");
        }
        void OnDisable() { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
    }
}
