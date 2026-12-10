
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18062c4c0(longlong param_1,longlong param_2)

{
  uint uVar1;
  undefined *puVar2;
  longlong lVar3;
  char cVar4;
  longlong lVar5;
  undefined8 uVar6;
  longlong *plVar7;
  uint uVar8;
  undefined4 uVar9;
  undefined *puVar10;
  undefined *puVar11;
  float fVar12;
  undefined4 auStackX_8 [2];
  undefined1 auStackX_10 [8];
  undefined4 auStackX_18 [2];
  undefined4 auStackX_20 [2];
  
  if ((*(int *)(_DAT_183bca7a8 + 0x58) == 0) ||
     (cVar4 = func_0x000180e1fe20(*(undefined8 *)(param_1 + 0x38),0x20000), cVar4 == '\0'))
  goto LAB_18062c6ec;
  uVar8 = *(uint *)(param_1 + 0x48);
  if ((uVar8 == 0xffffffff) || ((_DAT_1839cbf50 == 0 || (uVar8 == 0xfffffffe)))) {
LAB_18062c59f:
    uVar9 = 0xffffffff;
  }
  else {
    lVar5 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar8 & 0x7fff) >> 9) * 8);
    if ((lVar5 == 0) ||
       ((lVar5 = (ulonglong)(uVar8 & 0x1ff) * 0x70 + lVar5, lVar5 == 0 ||
        (*(uint *)(lVar5 + 0x10) != uVar8)))) goto LAB_18062c59f;
    FUN_1824dc580(*(undefined8 *)
                   ((ulonglong)(uVar8 & 0x1ff) * 0x70 +
                   *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar8 & 0x7fff) >> 9) * 8)),
                  auStackX_8);
    uVar9 = auStackX_8[0];
  }
  uVar8 = *(uint *)(param_1 + 0x48);
  if (((uVar8 == 0xffffffff) || (_DAT_1839cbf50 == 0)) || (uVar8 == 0xfffffffe)) {
LAB_18062c616:
    puVar11 = &UNK_182b0b2fc;
  }
  else {
    lVar5 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar8 & 0x7fff) >> 9) * 8);
    if (((lVar5 == 0) || (lVar5 = (ulonglong)(uVar8 & 0x1ff) * 0x70 + lVar5, lVar5 == 0)) ||
       (*(uint *)(lVar5 + 0x10) != uVar8)) goto LAB_18062c616;
    puVar10 = *(undefined **)
               (*(longlong *)
                 (*(longlong *)
                   ((ulonglong)(uVar8 & 0x1ff) * 0x70 +
                   *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar8 & 0x7fff) >> 9) * 8)) + 0x10) +
               0x20);
    puVar11 = &UNK_1829c0fa6;
    if (puVar10 != (undefined *)0x0) {
      puVar11 = puVar10;
    }
  }
  FUN_180a0e320(auStackX_10,
                *(undefined4 *)(*(longlong *)(*(longlong *)(param_1 + 0x38) + 0x10) + 0x38));
  fVar12 = (float)func_0x00018026efc0(auStackX_10);
  if (param_2 == 0) {
    puVar10 = &UNK_182b0b2fc;
    auStackX_18[0] = 0xffffffff;
  }
  else {
    FUN_1824dc580(param_2,auStackX_18);
    puVar2 = *(undefined **)(*(longlong *)(param_2 + 0x10) + 0x20);
    puVar10 = &UNK_1829c0fa6;
    if (puVar2 != (undefined *)0x0) {
      puVar10 = puVar2;
    }
  }
  FUN_1824dc580(*(undefined8 *)(param_1 + 0x38),auStackX_20);
  uVar6 = func_0x0001824bdcb0(*(undefined8 *)(*(longlong *)(param_1 + 0x38) + 0x10));
  Msg(&UNK_182b0b308,uVar6,auStackX_20[0],puVar10,auStackX_18[0],(double)fVar12,puVar11,uVar9);
LAB_18062c6ec:
  uVar8 = *(uint *)(param_1 + 0x48);
  lVar5 = 0;
  if ((uVar8 != 0xffffffff) && (_DAT_1839cbf50 != 0)) {
    if ((uVar8 == 0xfffffffe) ||
       ((lVar3 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar8 & 0x7fff) >> 9) * 8), lVar3 == 0
        || (plVar7 = (longlong *)((ulonglong)(uVar8 & 0x1ff) * 0x70 + lVar3),
           plVar7 == (longlong *)0x0)))) {
      plVar7 = (longlong *)0x0;
    }
    else if (*(uint *)(plVar7 + 2) != uVar8) {
      plVar7 = (longlong *)0x0;
    }
    if (plVar7 != (longlong *)0x0) {
      lVar5 = *plVar7;
    }
  }
  if (lVar5 != param_2) {
    if ((param_2 == 0) || (lVar5 = *(longlong *)(param_2 + 0x10), lVar5 == 0)) {
      uVar8 = 0xffffffff;
    }
    else {
      uVar1 = *(uint *)(lVar5 + 0x10);
      uVar8 = 0x7fff;
      if (uVar1 != 0xffffffff) {
        uVar8 = uVar1 & 0x7fff;
      }
      uVar8 = ((uVar1 >> 0xf) - (*(uint *)(lVar5 + 0x30) & 1)) * 0x8000 | uVar8;
    }
    *(uint *)(param_1 + 0x48) = uVar8;
    FUN_180a0e320(auStackX_8,
                  *(undefined4 *)(*(longlong *)(*(longlong *)(param_1 + 0x38) + 0x10) + 0x38));
    *(undefined4 *)(param_1 + 0x4c) = auStackX_8[0];
  }
  return;
}

