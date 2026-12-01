using UnityEngine;

namespace com.mrsquirrely.honeyliquid.Samples
{
    public class FreeCamera : MonoBehaviour
    {
        public float camSens = 0.1f;
        public float camSpeed = 1.0f;
        public float fov = 60.0f;
        
        private Vector3 camPos;
        private Vector3 camVel;
        private Vector3 lastMouse;
        private float camPhi;
        private float camTheta;

        protected void Start()
        {
            var mainCamera = Camera.main;

            if (mainCamera == null)
            {
                return;
            }
            
            camPos = mainCamera.transform.position;
            camVel = new Vector3(0f, 0f, 0f);
            lastMouse = SampleInput.MousePosition;
            camPhi = 22.5f;
            camTheta = 45.0f;
        }

        protected void Update()
        {
            UpdateCamera();
        }

        private Vector3 GetMousePosition()
        {
            var mainCamera = Camera.main;

            if (mainCamera == null)
            {
                return new Vector3(0, 10000, 0);
            }
            
            var ray = mainCamera.ScreenPointToRay(SampleInput.MousePosition);

            return Physics.Raycast(ray, out var hit) ? hit.point : new Vector3(0, 10000, 0);
        }

        private static Vector3 GetBaseInput()
        {
            var pVelocity = new Vector3();
            
            if (SampleInput.GetKey(KeyCode.W))
            {
                pVelocity += new Vector3(0, 0, 1);
            }
            
            if (SampleInput.GetKey(KeyCode.S))
            {
                pVelocity += new Vector3(0, 0, -1);
            }
            
            if (SampleInput.GetKey(KeyCode.A))
            {
                pVelocity += new Vector3(-1, 0, 0);
            }
            
            if (SampleInput.GetKey(KeyCode.D))
            {
                pVelocity += new Vector3(1, 0, 0);
            }
            
            return pVelocity;
        }

        private void UpdateCamera()
        {
            lastMouse = SampleInput.MousePosition - lastMouse;
            lastMouse = new Vector3(-lastMouse.y * camSens, lastMouse.x * camSens, 0.0f);
            if (SampleInput.GetMouseButton(0))
            {
                camPhi += lastMouse.x; camTheta += lastMouse.y;
            }
            lastMouse = SampleInput.MousePosition;

            camVel += Quaternion.Euler(camPhi, camTheta, 0) * GetBaseInput() * camSpeed;
            camPos += camVel * Time.smoothDeltaTime;
            camVel *= 0.9f;

            var mainCamera = Camera.main;
            
            //update projection matrix
            if (mainCamera != null)
            {
                mainCamera.transform.position = camPos;
                mainCamera.transform.rotation = Quaternion.Euler(camPhi, camTheta, 0);
                mainCamera.fieldOfView = fov;
            }
        }
    }
}
