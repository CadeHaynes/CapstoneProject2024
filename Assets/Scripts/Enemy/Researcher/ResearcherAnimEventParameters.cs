using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Enemy
{
    [CreateAssetMenu(menuName = "Enemy/Researcher/Animation Event Parameters", fileName = "ResearcherAnimationEventParameters")]
    public class ResearcherAnimEventParameters : ScriptableObject
    {
        public List<Muscle.Category> category;
        public List<float> rotation;
        public float addRotation1 = 0;
        public float addRotation2 = 0;
        public float force = 0;
    }
}
