using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace LastLantern.Tests.PlayMode
{
    // Play Mode test altyapısının bir kare ilerleyip çalıştığını doğrular. Gerçek testler geldiğinde silinebilir.
    public class SmokeTests
    {
        [UnityTest]
        public IEnumerator PlayMode_AdvancesOneFrame()
        {
            yield return null;
            Assert.Pass();
        }
    }
}
