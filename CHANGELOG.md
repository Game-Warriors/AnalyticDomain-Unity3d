  version : 0.2.0
  - Updated all five sample handlers to use string provider IDs and the current analytics interfaces.
  - Added task and coroutine loading support to the samples and fixed runtime dispatch for handler coroutines.
  - Updated shop handlers to track the purchase lifecycle and report revenue on completion. Shop pack clicks now pass the SKU and pack name.
  - Enabled the sample assembly in the Editor and player builds. Each handler still requires its provider's scripting define.
  - The Firebase sample's purchase payload requires Firebase Unity SDK 12.4 or later.

  version : 0.1.8
  adding WaitForLoadingCoroutine method in analytic system class to capable for loading handlers by IEnumerator

  version : 0.1.7
  fix linux error

  version : 0.1.6
  improve shop analytic abstraction and add new extension methods

  version : 0.1.5
  add new abstraction advertise analytic events

  version : 0.1.4
  change analytic type from enum to string, add new arguments to quest analytic

  version : 0.1.3
  add abstraction for quest and add level failed for level analytic

  version : 0.1.2
  add multiply params into custom event abstraction

  version : 0.1.1
  defining separate script assembly for samples