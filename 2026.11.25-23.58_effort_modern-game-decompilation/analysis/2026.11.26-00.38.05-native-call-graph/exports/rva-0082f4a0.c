
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18082f4a0(longlong *param_1)

{
  code *pcVar1;
  longlong *plVar2;
  char cVar3;
  int iVar4;
  uint uVar5;
  longlong lVar6;
  longlong lVar7;
  undefined8 uVar8;
  char *pcVar9;
  undefined4 *puVar10;
  float fVar11;
  undefined4 uVar12;
  float fVar13;
  float afStackX_8 [2];
  undefined4 auStackX_10 [2];
  undefined1 auStackX_18 [16];
  undefined1 auStack_98 [16];
  int aiStack_88 [2];
  longlong lStack_80;
  undefined8 uStack_78;
  
  FUN_18084f060(param_1[0x30e],0);
  FUN_1824dc580(param_1,afStackX_8);
  if ((*(int *)(_DAT_183823e00 + 0x44) + (int)afStackX_8[0]) % *(int *)(_DAT_183c62850 + 0x58) == 0)
  {
    lVar7 = param_1[0x69];
    lVar6 = func_0x000180e1f680(param_1);
    if ((char)lVar7 != *(char *)(lVar6 + 0x348)) {
      pcVar1 = *(code **)(*param_1 + 0x348);
      lVar7 = func_0x000180e1f680(param_1);
      (*pcVar1)(param_1,*(undefined1 *)(lVar7 + 0x348));
    }
    FUN_180807790(param_1[0x30e]);
    FUN_1807fc230(param_1[0x30e]);
    cVar3 = FUN_18083f670(param_1[0x30e],param_1 + 0x2f8);
    if (cVar3 == '\0') {
      lVar7 = param_1[0x30e];
      if (*(char *)(lVar7 + 0x4ba0) != '\0') {
        FUN_180a0e320(auStackX_10,
                      *(undefined4 *)(*(longlong *)(*(longlong *)(lVar7 + 0x18) + 0x10) + 0x38));
        uVar8 = func_0x000180252080(auStackX_18,lVar7 + 0x4ba4,
                                    *(undefined4 *)(*(longlong *)(lVar7 + 0x4b98) + 0xc));
        pcVar9 = (char *)func_0x0001802539c0(auStackX_10,afStackX_8,uVar8);
        if (*pcVar9 == -1) goto LAB_18082f678;
      }
      if ((*(float *)(*(longlong *)(lVar7 + 0x4b98) + 200) != 0.0) &&
         (lVar6 = *(longlong *)(lVar7 + 0x18), *(int *)(lVar6 + 0x1370) != 0)) {
        uVar8 = func_0x000180252080(auStackX_18,lVar7 + 0x4aec);
        FUN_180a0e320(auStackX_10,*(undefined4 *)(*(longlong *)(lVar6 + 0x10) + 0x38));
        pcVar9 = (char *)func_0x0001802539c0(uVar8,afStackX_8,auStackX_10);
        if (*pcVar9 < '\x01') {
          cVar3 = FUN_18084b390(lVar7);
          if (cVar3 == '\0') {
            FUN_18084fa80(lVar7);
          }
          FUN_180a0e320(afStackX_8,
                        *(undefined4 *)(*(longlong *)(*(longlong *)(lVar7 + 0x18) + 0x10) + 0x38));
          *(float *)(lVar7 + 0x4aec) = afStackX_8[0];
        }
      }
    }
  }
LAB_18082f678:
  cVar3 = (**(code **)(*(longlong *)param_1[0x30d] + 0x530))();
  if ((((cVar3 != '\0') && (cVar3 = FUN_18082ec80(param_1), cVar3 == '\0')) &&
      (cVar3 = FUN_180830430(param_1), cVar3 == '\0')) &&
     ((cVar3 = FUN_180830110(param_1), cVar3 == '\0' &&
      (cVar3 = FUN_180830f10(param_1), cVar3 == '\0')))) {
    if ((*(char *)(_DAT_183c62890 + 0x58) == '\0') &&
       (lVar7 = param_1[0x30e], *(float *)(lVar7 + 0x4a98) != 0.0)) {
      lVar6 = *(longlong *)(*(longlong *)(lVar7 + 0x4b90) + 800);
      iVar4 = func_0x000181d544d0(*(undefined8 *)(lVar7 + 0x18));
      fVar13 = *(float *)(lVar6 + 0xcac);
      fVar11 = (float)func_0x000180a0e280(*(undefined4 *)
                                           (*(longlong *)(*(longlong *)(lVar7 + 0x18) + 0x10) + 0x38
                                           ));
      auStackX_10[0] = 0;
      afStackX_8[0] =
           *(float *)(lVar7 + 0x4a98) -
           fVar11 * (float)iVar4 * fVar13 * (float)*(int *)(*(longlong *)(lVar7 + 0x4b98) + 0xa4);
      uVar12 = func_0x000180246860(auStackX_10,afStackX_8);
      *(undefined4 *)(lVar7 + 0x4a98) = uVar12;
      lVar6 = *(longlong *)(*(longlong *)(lVar7 + 0x4b90) + 800);
      iVar4 = func_0x000181d544d0(*(undefined8 *)(lVar7 + 0x18));
      fVar13 = (float)iVar4 * *(float *)(lVar6 + 0xca8);
      if ((fVar13 < *(float *)(lVar7 + 0x4a98) || fVar13 == *(float *)(lVar7 + 0x4a98)) &&
         (*(char *)(*(longlong *)(lVar7 + 0x4b98) + 0x91) != '\0')) {
        FUN_180a0e320(auStackX_10,
                      *(undefined4 *)(*(longlong *)(*(longlong *)(lVar7 + 0x18) + 0x10) + 0x38));
        pcVar9 = (char *)func_0x0001802539c0(auStackX_10,afStackX_8,lVar7 + 0x4a9c);
        if (*pcVar9 != -1) {
          fVar13 = *(float *)(*(longlong *)(lVar7 + 0x4b98) + 0x94);
          cVar3 = FUN_1807de1e0(lVar7);
          if (cVar3 != '\0') {
            fVar13 = fVar13 * *(float *)(*(longlong *)(lVar7 + 0x4b98) + 0x98);
          }
          uVar12 = *(undefined4 *)(*(longlong *)(lVar7 + 0x4b98) + 0x9c);
          FUN_180a0e320(afStackX_8,
                        *(undefined4 *)(*(longlong *)(*(longlong *)(lVar7 + 0x18) + 0x10) + 0x38));
          puVar10 = (undefined4 *)func_0x000180252080(auStackX_10,afStackX_8,uVar12);
          *(undefined4 *)(lVar7 + 0x4a9c) = *puVar10;
          fVar11 = (float)RandomFloat();
          if (fVar13 < fVar11) {
            FUN_1807f67b0(param_1);
            goto LAB_18082f9f3;
          }
        }
      }
    }
    cVar3 = FUN_180830af0(param_1);
    if (cVar3 == '\0') {
      lVar7 = param_1[0x30e];
      lStack_80 = 0;
      uStack_78 = 0;
      plVar2 = *(longlong **)(lVar7 + 0x18);
      aiStack_88[0] = 0;
      (**(code **)(*plVar2 + 0x5c8))(plVar2,auStack_98);
      FUN_180c45b60(*(undefined1 *)(*(longlong *)(lVar7 + 0x18) + 0x348),auStack_98,_DAT_182b5a11c,
                    plVar2,aiStack_88,0x40000,4,0,0,0x7fffffff);
      if (aiStack_88[0] < 1) {
        aiStack_88[0] = 0;
        if ((uStack_78 & 0xc000000000000000) == 0) {
          uVar5 = uStack_78._4_4_;
          if (lStack_80 != 0) {
            (**(code **)(**(longlong **)g_pMemAlloc_exref + 0x18))();
            lStack_80 = 0;
            uVar5 = uStack_78._4_4_;
          }
          uStack_78 = uStack_78 & 0xffffffff00000000;
          if (((uVar5 & 0xc0000000) == 0) && (lStack_80 != 0)) {
            (**(code **)(**(longlong **)g_pMemAlloc_exref + 0x18))();
          }
        }
        FUN_1808311c0(param_1);
      }
      else {
        FUN_1810f2c90(param_1 + 0x306,0x100000000,1);
        aiStack_88[0] = 0;
        if ((uStack_78 & 0xc000000000000000) == 0) {
          uVar5 = uStack_78._4_4_;
          if (lStack_80 != 0) {
            (**(code **)(**(longlong **)g_pMemAlloc_exref + 0x18))();
            lStack_80 = 0;
            uVar5 = uStack_78._4_4_;
          }
          uStack_78 = uStack_78 & 0xffffffff00000000;
          if (((uVar5 & 0xc0000000) == 0) && (lStack_80 != 0)) {
            (**(code **)(**(longlong **)g_pMemAlloc_exref + 0x18))();
          }
        }
      }
    }
  }
LAB_18082f9f3:
  cVar3 = FUN_1809f5910(_DAT_184320808,param_1[0x30d]);
  if (cVar3 != '\0') {
    FUN_1808470c0(param_1[0x30e]);
  }
  return;
}

