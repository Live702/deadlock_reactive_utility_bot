
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

uint * FUN_1807faa30(longlong param_1,uint *param_2,float param_3)

{
  longlong *plVar1;
  uint uVar2;
  longlong lVar3;
  uint *puVar4;
  float fVar5;
  undefined4 uVar6;
  float afStackX_8 [2];
  float afStackX_18 [2];
  undefined1 auStack_68 [16];
  int aiStack_58 [2];
  uint *puStack_50;
  undefined8 uStack_48;
  int aiStack_40 [2];
  uint *puStack_38;
  undefined8 uStack_30;
  
  lVar3 = *(longlong *)(param_1 + 0x4b98);
  afStackX_18[0] = param_3;
  FUN_180a0e320(afStackX_8,
                *(undefined4 *)(*(longlong *)(*(longlong *)(param_1 + 0x18) + 0x10) + 0x38));
  fVar5 = (float)func_0x00018026efc0(afStackX_8);
  if ((fVar5 < (float)*(int *)(lVar3 + 0xec)) ||
     (((((uVar2 = *(uint *)(param_1 + 0x4af8), uVar2 != 0xffffffff && (_DAT_1839cbf50 != 0)) &&
        (uVar2 != 0xfffffffe)) &&
       ((lVar3 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar2 & 0x7fff) >> 9) * 8), lVar3 != 0
        && (lVar3 = (ulonglong)(uVar2 & 0x1ff) * 0x70 + lVar3, lVar3 != 0)))) &&
      (*(uint *)(lVar3 + 0x10) == uVar2)))) {
    *param_2 = 0xffffffff;
  }
  else {
    if (param_3 < 0.0) {
      afStackX_18[0] = *(float *)(*(longlong *)(param_1 + 0x4b98) + 0xf8) / _DAT_1829d730c;
    }
    afStackX_8[0] = *(float *)(*(longlong *)(param_1 + 0x4b98) + 0xf8) / _DAT_1829d730c;
    uVar6 = func_0x0001802468c0(afStackX_8,afStackX_18);
    puStack_38 = (uint *)0x0;
    uStack_30 = 0;
    aiStack_40[0] = 0;
    FUN_180a0e320(afStackX_8,
                  *(undefined4 *)(*(longlong *)(*(longlong *)(param_1 + 0x18) + 0x10) + 0x38));
    fVar5 = (float)func_0x00018026efc0(afStackX_8);
    if ((int)fVar5 % 100 < *(int *)(*(longlong *)(param_1 + 0x4b98) + 0xf0)) {
      plVar1 = *(longlong **)(param_1 + 0x18);
      (**(code **)(*plVar1 + 0x5c8))(plVar1,auStack_68);
      FUN_180c45b60(*(undefined1 *)(*(longlong *)(param_1 + 0x18) + 0x348),auStack_68,uVar6,plVar1,
                    aiStack_40,0x40,0xc,0,0,0x7fffffff);
    }
    lVar3 = *(longlong *)(param_1 + 0x4b98);
    puStack_50 = (uint *)0x0;
    uStack_48 = 0;
    aiStack_58[0] = 0;
    FUN_180a0e320(afStackX_8,
                  *(undefined4 *)(*(longlong *)(*(longlong *)(param_1 + 0x18) + 0x10) + 0x38));
    fVar5 = (float)func_0x00018026efc0(afStackX_8);
    if ((int)fVar5 % 100 < *(int *)(lVar3 + 0xf4)) {
      plVar1 = *(longlong **)(param_1 + 0x18);
      (**(code **)(*plVar1 + 0x5c8))(plVar1,auStack_68);
      FUN_180c45b60(*(undefined1 *)(*(longlong *)(param_1 + 0x18) + 0x348),auStack_68,uVar6,plVar1,
                    aiStack_58,0x4000,0xc,0,0,0x7fffffff);
    }
    if (0 < aiStack_40[0]) {
      func_0x000180c50390(aiStack_40);
      for (puVar4 = puStack_38; puVar4 != puStack_38 + (longlong)aiStack_40[0] * 3;
          puVar4 = puVar4 + 3) {
        uVar2 = *puVar4;
        if (((uVar2 != 0xffffffff) && (_DAT_1839cbf50 != 0)) &&
           ((uVar2 != 0xfffffffe &&
            (((lVar3 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar2 & 0x7fff) >> 9) * 8),
              lVar3 != 0 && (lVar3 = (ulonglong)(uVar2 & 0x1ff) * 0x70 + lVar3, lVar3 != 0)) &&
             (*(uint *)(lVar3 + 0x10) == uVar2)))))) {
          *param_2 = uVar2;
          aiStack_58[0] = 0;
          if ((uStack_48 & 0xc000000000000000) != 0) goto LAB_1807faec5;
          uVar2 = uStack_48._4_4_;
          if (puStack_50 != (uint *)0x0) {
            (**(code **)(**(longlong **)g_pMemAlloc_exref + 0x18))
                      (*(longlong **)g_pMemAlloc_exref,puStack_50);
            puStack_50 = (uint *)0x0;
            uVar2 = uStack_48._4_4_;
          }
          uStack_48 = uStack_48 & 0xffffffff00000000;
          if ((uVar2 & 0xc0000000) != 0) goto LAB_1807faec5;
          if (puStack_50 == (uint *)0x0) goto LAB_1807faec1;
          goto LAB_1807faea9;
        }
      }
    }
    if (0 < aiStack_58[0]) {
      func_0x000180c50390(aiStack_58);
      for (puVar4 = puStack_50; puVar4 != puStack_50 + (longlong)aiStack_58[0] * 3;
          puVar4 = puVar4 + 3) {
        uVar2 = *puVar4;
        if ((((uVar2 != 0xffffffff) && (_DAT_1839cbf50 != 0)) &&
            ((uVar2 != 0xfffffffe &&
             ((lVar3 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar2 & 0x7fff) >> 9) * 8),
              lVar3 != 0 && (lVar3 = (ulonglong)(uVar2 & 0x1ff) * 0x70 + lVar3, lVar3 != 0)))))) &&
           (*(uint *)(lVar3 + 0x10) == uVar2)) {
          *param_2 = uVar2;
          aiStack_58[0] = 0;
          if ((uStack_48 & 0xc000000000000000) == 0) {
            uVar2 = uStack_48._4_4_;
            if (puStack_50 != (uint *)0x0) {
              (**(code **)(**(longlong **)g_pMemAlloc_exref + 0x18))
                        (*(longlong **)g_pMemAlloc_exref,puStack_50);
              puStack_50 = (uint *)0x0;
              uVar2 = uStack_48._4_4_;
            }
            uStack_48 = uStack_48 & 0xffffffff00000000;
            if ((uVar2 & 0xc0000000) == 0) {
              if (puStack_50 != (uint *)0x0) {
                (**(code **)(**(longlong **)g_pMemAlloc_exref + 0x18))
                          (*(longlong **)g_pMemAlloc_exref,puStack_50);
                puStack_50 = (uint *)0x0;
              }
              uStack_48 = uStack_48 & 0xffffffff00000000;
            }
          }
          goto LAB_1807faec5;
        }
      }
    }
    *param_2 = 0xffffffff;
    aiStack_58[0] = 0;
    if ((uStack_48 & 0xc000000000000000) == 0) {
      uVar2 = uStack_48._4_4_;
      if (puStack_50 != (uint *)0x0) {
        (**(code **)(**(longlong **)g_pMemAlloc_exref + 0x18))
                  (*(longlong **)g_pMemAlloc_exref,puStack_50);
        puStack_50 = (uint *)0x0;
        uVar2 = uStack_48._4_4_;
      }
      uStack_48 = uStack_48 & 0xffffffff00000000;
      if ((uVar2 & 0xc0000000) == 0) {
        if (puStack_50 != (uint *)0x0) {
LAB_1807faea9:
          (**(code **)(**(longlong **)g_pMemAlloc_exref + 0x18))
                    (*(longlong **)g_pMemAlloc_exref,puStack_50);
          puStack_50 = (uint *)0x0;
        }
LAB_1807faec1:
        uStack_48 = uStack_48 & 0xffffffff00000000;
      }
    }
LAB_1807faec5:
    aiStack_40[0] = 0;
    if ((uStack_30 & 0xc000000000000000) == 0) {
      uVar2 = uStack_30._4_4_;
      if (puStack_38 != (uint *)0x0) {
        (**(code **)(**(longlong **)g_pMemAlloc_exref + 0x18))();
        puStack_38 = (uint *)0x0;
        uVar2 = uStack_30._4_4_;
      }
      uStack_30 = uStack_30 & 0xffffffff00000000;
      if (((uVar2 & 0xc0000000) == 0) && (puStack_38 != (uint *)0x0)) {
        (**(code **)(**(longlong **)g_pMemAlloc_exref + 0x18))();
      }
    }
  }
  return param_2;
}

