
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

ulonglong FUN_180804160(longlong param_1)

{
  uint uVar1;
  longlong lVar2;
  longlong *plVar3;
  ulonglong uVar4;
  undefined1 auStackX_8 [32];
  
  uVar1 = *(uint *)(param_1 + 0x48);
  if ((uVar1 != 0xffffffff) && (_DAT_1839cbf50 != 0)) {
    if ((uVar1 == 0xfffffffe) ||
       ((lVar2 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar1 & 0x7fff) >> 9) * 8), lVar2 == 0
        || (plVar3 = (longlong *)((ulonglong)(uVar1 & 0x1ff) * 0x70 + lVar2),
           plVar3 == (longlong *)0x0)))) {
      plVar3 = (longlong *)0x0;
    }
    else if (*(uint *)(plVar3 + 2) != uVar1) {
      plVar3 = (longlong *)0x0;
    }
    if ((plVar3 != (longlong *)0x0) && (*plVar3 != 0)) {
      FUN_180a0e320(auStackX_8,
                    *(undefined4 *)(*(longlong *)(*(longlong *)(param_1 + 0x38) + 0x10) + 0x38));
      uVar4 = func_0x000180252070(auStackX_8,param_1 + 0x4c);
      return uVar4;
    }
  }
  return (ulonglong)_DAT_1829d740c;
}

