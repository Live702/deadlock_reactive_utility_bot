
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

ulonglong FUN_1808311c0(longlong param_1)

{
  uint uVar1;
  longlong lVar2;
  ulonglong uVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  undefined8 uVar6;
  longlong lVar7;
  undefined8 uStack_48;
  undefined4 uStack_40;
  float afStack_38 [2];
  undefined8 uStack_30;
  undefined4 uStack_28;
  
  uVar3 = _DAT_183c62890;
  if ((*(char *)(_DAT_183c62890 + 0x58) != '\0') || (uVar3 = FUN_1807e4360(), (char)uVar3 == '\0'))
  goto LAB_180831357;
  uVar1 = *(uint *)(param_1 + 0x187c);
  lVar7 = 0;
  if ((uVar1 == 0xffffffff) || (_DAT_1839cbf50 == 0)) {
LAB_180831249:
    uVar6 = 0;
  }
  else {
    if (((uVar1 == 0xfffffffe) ||
        (lVar2 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar1 & 0x7fff) >> 9) * 8), lVar2 == 0)
        ) || (puVar4 = (undefined8 *)((ulonglong)(uVar1 & 0x1ff) * 0x70 + lVar2),
             puVar4 == (undefined8 *)0x0)) {
      puVar4 = (undefined8 *)0x0;
    }
    else if (*(uint *)(puVar4 + 2) != uVar1) {
      puVar4 = (undefined8 *)0x0;
    }
    if (puVar4 == (undefined8 *)0x0) goto LAB_180831249;
    uVar6 = *puVar4;
  }
  FUN_180269610(uVar6,afStack_38);
  uVar1 = *(uint *)(param_1 + 0x187c);
  if ((uVar1 == 0xffffffff) || (_DAT_1839cbf50 == 0)) {
LAB_1808312b3:
    uVar6 = 0;
  }
  else {
    if ((uVar1 == 0xfffffffe) ||
       ((lVar2 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar1 & 0x7fff) >> 9) * 8), lVar2 == 0
        || (puVar4 = (undefined8 *)((ulonglong)(uVar1 & 0x1ff) * 0x70 + lVar2),
           puVar4 == (undefined8 *)0x0)))) {
      puVar4 = (undefined8 *)0x0;
    }
    else if (*(uint *)(puVar4 + 2) != uVar1) {
      puVar4 = (undefined8 *)0x0;
    }
    if (puVar4 == (undefined8 *)0x0) goto LAB_1808312b3;
    uVar6 = *puVar4;
  }
  uStack_48 = uStack_30;
  uStack_40 = uStack_28;
  uVar3 = FUN_1802b7d20(uVar6,&uStack_48);
  if ((char)uVar3 == '\0') {
    uVar1 = *(uint *)(param_1 + 0x187c);
    if ((uVar1 != 0xffffffff) && (_DAT_1839cbf50 != 0)) {
      if ((uVar1 == 0xfffffffe) ||
         ((lVar2 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar1 & 0x7fff) >> 9) * 8),
          lVar2 == 0 ||
          (plVar5 = (longlong *)((ulonglong)(uVar1 & 0x1ff) * 0x70 + lVar2),
          plVar5 == (longlong *)0x0)))) {
        plVar5 = (longlong *)0x0;
      }
      else if (*(uint *)(plVar5 + 2) != uVar1) {
        plVar5 = (longlong *)0x0;
      }
      if (plVar5 != (longlong *)0x0) {
        lVar7 = *plVar5;
      }
    }
    uVar3 = *(ulonglong *)(lVar7 + 800);
    if (*(float *)(uVar3 + 0x1080) <= afStack_38[0]) {
      *(ulonglong *)(param_1 + 0x1730) = *(ulonglong *)(param_1 + 0x1730) | 4;
      return CONCAT71((int7)(uVar3 >> 8),1);
    }
  }
LAB_180831357:
  return uVar3 & 0xffffffffffffff00;
}

