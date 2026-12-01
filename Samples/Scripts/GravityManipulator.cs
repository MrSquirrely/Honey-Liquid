using UnityEngine;
using com.mrsquirrely.honeyliquid.Solver;

namespace com.mrsquirrely.honeyliquid.Samples
{
    public class GravityManipulator : MonoBehaviour
    {
        HoneyLiquid liquid;

        // Start is called before the first frame update
        void Start()
        {
            liquid = GetComponent<HoneyLiquid>();
        }

        // Update is called once per frame
        void Update()
        {
            if (SampleInput.GetKey(KeyCode.UpArrow))
            {
                liquid.solverParameters.Gravity.y = 9.81f;
                liquid.solverParameters.Gravity.x = 0.0f;
            }

            if (SampleInput.GetKey(KeyCode.DownArrow))
            {
                liquid.solverParameters.Gravity.y = -9.81f;
                liquid.solverParameters.Gravity.x = 0.0f;
            }

            if (SampleInput.GetKey(KeyCode.RightArrow))
            {
                liquid.solverParameters.Gravity.y = 0.0f;
                liquid.solverParameters.Gravity.x = 9.81f;
            }

            if (SampleInput.GetKey(KeyCode.LeftArrow))
            {
                liquid.solverParameters.Gravity.x = -9.81f;
                liquid.solverParameters.Gravity.y = 0.0f;
            }

            if (SampleInput.GetKey(KeyCode.O))
            {
                liquid.solverParameters.Gravity.x = 0.0f;
                liquid.solverParameters.Gravity.y = 0.0f;
            }
        }
    }
}
