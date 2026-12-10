
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180831f50(longlong param_1)

{
  int *piVar1;
  uint uVar2;
  int iVar3;
  char cVar4;
  undefined1 uVar5;
  code *pcVar6;
  longlong lVar7;
  longlong *plVar8;
  undefined8 uVar9;
  undefined4 uVar10;
  undefined8 *puVar11;
  longlong lVar12;
  undefined4 uVar13;
  undefined8 uVar14;
  undefined8 uVar15;
  bool bVar16;
  undefined4 uVar17;
  float fVar18;
  uint auStackX_8 [2];
  float fStack_148;
  float fStack_144;
  float fStack_140;
  undefined *puStack_138;
  undefined8 uStack_130;
  undefined *puStack_128;
  float fStack_120;
  float fStack_11c;
  float fStack_118;
  float fStack_114;
  float fStack_110;
  float fStack_10c;
  undefined *puStack_108;
  undefined4 uStack_100;
  undefined *apuStack_f8 [7];
  longlong lStack_c0;
  undefined1 auStack_98 [32];
  undefined4 uStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined4 uStack_58;
  undefined4 uStack_54;
  undefined4 uStack_50;
  undefined4 uStack_4c;
  undefined *puStack_48;
  
  uStack_130 = 0x3ac;
  puStack_138 = &UNK_182b53bb0;
  puStack_128 = &UNK_182b53ba0;
  puStack_48 = &UNK_182b53ba0;
  uVar15 = 0;
  uStack_58 = 0x82b53bb0;
  uStack_54 = 1;
  uStack_50 = 0x3ac;
  uStack_4c = 0;
  pcVar6 = (code *)_EnterScopeInternalBudgetFlags___VProfScopeHelper__0A__0A___SAP6AXXZPEBDAEAUVProfBudgetGroupCallSite__AEBVCUtlSourceLocation___Z
                             (&UNK_182b53c08,0x183703508,&uStack_58);
  lVar7 = FUN_180e1f350(*(undefined8 *)(param_1 + 0x18));
  if (((lVar7 == 0) ||
      (uVar2 = *(uint *)(*(longlong *)(param_1 + 0x18) + 0xd38), uVar2 == 0xffffffff)) ||
     (_DAT_1839cbf50 == 0)) goto LAB_180832712;
  if (((uVar2 == 0xfffffffe) ||
      (lVar7 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar2 & 0x7fff) >> 9) * 8), lVar7 == 0))
     || (plVar8 = (longlong *)((ulonglong)(uVar2 & 0x1ff) * 0x70 + lVar7), plVar8 == (longlong *)0x0
        )) {
    plVar8 = (longlong *)0x0;
  }
  else if (*(uint *)(plVar8 + 2) != uVar2) {
    plVar8 = (longlong *)0x0;
  }
  if ((plVar8 == (longlong *)0x0) || (*plVar8 == 0)) goto LAB_180832712;
  if (*(char *)(_DAT_183c626b8 + 0x58) != '\0') {
    lVar7 = func_0x0001805efdd0(*(undefined8 *)(param_1 + 0x4b90));
    if ((lVar7 == 0) || (lVar7 = *(longlong *)(lVar7 + 0x10), lVar7 == 0)) {
      auStackX_8[0] = 0xffffffff;
    }
    else {
      uVar2 = *(uint *)(lVar7 + 0x10);
      auStackX_8[0] = 0x7fff;
      if (uVar2 != 0xffffffff) {
        auStackX_8[0] = uVar2 & 0x7fff;
      }
      auStackX_8[0] = ((uVar2 >> 0xf) - (*(uint *)(lVar7 + 0x30) & 1)) * 0x8000 | auStackX_8[0];
    }
    cVar4 = func_0x0001803ab7a0(auStackX_8);
    if (cVar4 != '\0') {
      uVar9 = FUN_1807fe820(param_1,auStackX_8);
      plVar8 = (longlong *)func_0x0001803ab800(uVar9);
      cVar4 = (**(code **)(*plVar8 + 0x538))(plVar8);
      uVar17 = func_0x000180800a80(param_1);
      uVar9 = FUN_1807fe820(param_1,auStackX_8);
      plVar8 = (longlong *)func_0x0001803ab800(uVar9);
      uVar9 = (**(code **)(*plVar8 + 0x5c8))(plVar8,&puStack_138);
      (**(code **)(**(longlong **)(param_1 + 0x18) + 0x5c8))
                (*(longlong **)(param_1 + 0x18),&fStack_148);
      bVar16 = cVar4 == '\0';
      uVar13 = 0xff;
      if (bVar16) {
        uVar13 = 100;
      }
      uVar10 = 0;
      if (bVar16) {
        uVar10 = 0xff;
      }
      uVar14 = 0;
      if (bVar16) {
        uVar14 = 0xff;
      }
      FUN_181dacbc0(&fStack_148,uVar9,0xff,uVar14,uVar10,uVar13,1,uVar17);
      uVar17 = func_0x000180800a80(param_1);
      uVar9 = FUN_1807fe820(param_1,auStackX_8);
      plVar8 = (longlong *)func_0x0001803ab800(uVar9);
      uVar9 = (**(code **)(*plVar8 + 0x5c8))(plVar8,&puStack_138);
      uVar13 = 0;
      if (cVar4 == '\0') {
        uVar13 = 0xff;
      }
      uVar14 = 0;
      if (cVar4 == '\0') {
        uVar14 = 0xff;
      }
      FUN_181dbb1b0(uVar9,_DAT_182b5a110,0xff,uVar14,uVar13,1,uVar17);
    }
  }
  piVar1 = (int *)(param_1 + 0x4be0);
  *piVar1 = *piVar1 + -1;
  if (*piVar1 < 0) {
    uVar5 = FUN_1807e1aa0(param_1);
    *(undefined1 *)(param_1 + 0x4aa0) = uVar5;
    uVar5 = FUN_1807e1880(param_1);
    *(undefined1 *)(param_1 + 0x4aa1) = uVar5;
    *(undefined4 *)(param_1 + 0x4be0) = *(undefined4 *)(*(longlong *)(param_1 + 0x4b98) + 0x10c);
  }
  uStack_100 = 0;
  puStack_108 = &UNK_182b488b0;
  FUN_180cb0770(apuStack_f8,0,0);
  puStack_108 = &UNK_182b488f8;
  apuStack_f8[0] = &UNK_182b48940;
  func_0x0001810f09a0(auStack_98);
  uStack_78 = 0;
  puStack_108 = &UNK_182b489d0;
  uStack_70 = 0;
  apuStack_f8[0] = &UNK_182b48a18;
  uStack_68 = 0;
  FUN_180814410(param_1,&puStack_108);
  if (*(char *)(_DAT_183c627a0 + 0x58) != '\0') {
    (**(code **)(**(longlong **)(param_1 + 0x18) + 0x5c8))
              (*(longlong **)(param_1 + 0x18),&fStack_114);
    FUN_180266d00(*(undefined8 *)(param_1 + 0x18),&fStack_120);
    fStack_148 = fStack_120 * _DAT_1829d73c4 + fStack_114;
    fStack_140 = fStack_118 * _DAT_1829d73c4 + fStack_10c;
    fStack_144 = fStack_11c * _DAT_1829d73c4 + fStack_110;
    (**(code **)(**(longlong **)(param_1 + 0x18) + 0x5c8))
              (*(longlong **)(param_1 + 0x18),&puStack_138);
    FUN_181dacbc0(&puStack_138,&fStack_148,0xff,0,0,0xff,1,0);
  }
  cVar4 = FUN_18081a2b0(param_1);
  if (cVar4 == '\0') {
    FUN_180822580(*(undefined **)(param_1 + 0x4b90),*(float *)(_DAT_183823e00 + 0x54));
  }
  else {
    if (*(int *)(param_1 + 0x4bb0) < 1) {
      if (((_DAT_1829d73f8 == *(float *)(param_1 + 0x4bd0)) &&
          (_DAT_1829d73f8 == *(float *)(param_1 + 0x4bd4))) &&
         (_DAT_1829d73f8 == *(float *)(param_1 + 0x4bd8))) {
        cVar4 = FUN_18081a490(param_1);
        if ((cVar4 != '\0') || (cVar4 = FUN_18081a690(param_1), cVar4 != '\0')) {
          FUN_180833720(param_1,&puStack_108);
        }
      }
      else {
        FUN_18081fd70(param_1,&puStack_108);
      }
    }
    else {
      FUN_1807fbe60(param_1,&puStack_108);
    }
    FUN_1807fb620(param_1,&puStack_108);
    uVar2 = *(uint *)(_DAT_183c625f8 + 0x58);
    if (((int)uVar2 < 0) ||
       (FUN_1824dc580(*(undefined8 *)(param_1 + 0x18),auStackX_8), uVar2 == auStackX_8[0])) {
      FUN_1807dca80(param_1 + 0x4aa8,&puStack_108);
    }
    iVar3 = *(int *)(param_1 + 0x4ac0);
    if ((iVar3 != -1) && (iVar3 < *(int *)(param_1 + 0x4aa8))) {
      plVar8 = (longlong *)((longlong)iVar3 * 0xa8 + *(longlong *)(param_1 + 0x4ab0));
      (**(code **)(*plVar8 + 0x30))(plVar8);
      FUN_180cb1d40(apuStack_f8,plVar8 + 2);
      uStack_100 = (undefined4)plVar8[1];
      if (*(code **)(puStack_108 + 0x38) == FUN_18083d190) {
        FUN_18083d0f0();
      }
      else {
        (**(code **)(puStack_108 + 0x38))(&puStack_108);
      }
      uStack_78 = (undefined4)plVar8[0x12];
      uStack_100 = *(undefined4 *)(_DAT_183823e00 + 0x44);
      *(int *)(param_1 + 0x4ac0) = *(int *)(param_1 + 0x4ac0) + 1;
      if ((*(int *)(param_1 + 0x4aa8) <= *(int *)(param_1 + 0x4ac0)) &&
         (*(undefined4 *)(param_1 + 0x4ac0) = 0xffffffff, *(char *)(_DAT_183c62608 + 0x58) != '\0'))
      {
        FUN_1808471c0(param_1);
      }
    }
    FUN_180831c90(param_1,&puStack_108);
    uVar2 = *(uint *)(_DAT_183c62708 + 0x58);
    if (((((int)uVar2 < 0) ||
         (FUN_1824dc580(*(undefined8 *)(param_1 + 0x18),auStackX_8), uVar2 == auStackX_8[0])) ||
        (cVar4 = FUN_18081a690(param_1), cVar4 != '\0')) &&
       (*(char *)(_DAT_183c62568 + 0x58) != '\0')) {
      bVar16 = true;
    }
    else {
      bVar16 = false;
    }
    cVar4 = FUN_180a27470(_DAT_184320808);
    if ((cVar4 != '\0') && (!bVar16)) {
      FUN_18085c590(&puStack_108,&fStack_148);
      fStack_148 = *(float *)(_DAT_183c62558 + 0x58);
      FUN_18085bd20(&puStack_108,&fStack_148);
    }
    lVar7 = 0x1837860d0;
    if (lStack_c0 != 0) {
      lVar7 = lStack_c0;
    }
    if (*(float *)(lVar7 + 0x58) <= 0.0) {
      fVar18 = (float)func_0x000180801f70(&puStack_108);
      if (fVar18 < 0.0) {
        uVar9 = 0x10;
        goto LAB_1808325b3;
      }
    }
    else {
      uVar9 = 8;
LAB_1808325b3:
      FUN_1810f2c90(auStack_98,uVar9,1);
    }
    lVar7 = 0x1837860d0;
    if (lStack_c0 != 0) {
      lVar7 = lStack_c0;
    }
    if (*(float *)(lVar7 + 0x5c) <= 0.0) {
      fVar18 = (float)func_0x000180801f90(&puStack_108);
      if (fVar18 < 0.0) {
        uVar9 = 0x400;
        goto LAB_1808325f1;
      }
    }
    else {
      uVar9 = 0x200;
LAB_1808325f1:
      FUN_1810f2c90(auStack_98,uVar9,1);
    }
    uVar2 = *(uint *)(*(longlong *)(param_1 + 0x18) + 0xd38);
    if ((uVar2 != 0xffffffff) && (_DAT_1839cbf50 != 0)) {
      if ((uVar2 == 0xfffffffe) ||
         ((lVar7 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar2 & 0x7fff) >> 9) * 8),
          lVar7 == 0 ||
          (puVar11 = (undefined8 *)((ulonglong)(uVar2 & 0x1ff) * 0x70 + lVar7),
          puVar11 == (undefined8 *)0x0)))) {
        puVar11 = (undefined8 *)0x0;
      }
      else if (*(uint *)(puVar11 + 2) != uVar2) {
        puVar11 = (undefined8 *)0x0;
      }
      if (puVar11 != (undefined8 *)0x0) {
        uVar15 = *puVar11;
      }
    }
    FUN_181bc7be0(uVar15,&puStack_108,1,0,_DAT_1829d740c);
    lVar7 = 0x1837860d0;
    if (lStack_c0 != 0) {
      lVar7 = lStack_c0;
    }
    lVar12 = 0x183801410;
    if (*(longlong *)(lVar7 + 0x40) != 0) {
      lVar12 = *(longlong *)(lVar7 + 0x40);
    }
    func_0x00018024fa80(&fStack_148,*(undefined4 *)(lVar12 + 0x18),*(undefined4 *)(lVar12 + 0x1c),
                        *(undefined4 *)(lVar12 + 0x20));
    *(ulonglong *)(param_1 + 0x492c) = CONCAT44(fStack_144,fStack_148);
    *(float *)(param_1 + 0x4934) = fStack_140;
  }
  FUN_180cb07f0(apuStack_f8);
  puStack_108 = &UNK_182b488b0;
LAB_180832712:
  (*pcVar6)();
  return;
}

