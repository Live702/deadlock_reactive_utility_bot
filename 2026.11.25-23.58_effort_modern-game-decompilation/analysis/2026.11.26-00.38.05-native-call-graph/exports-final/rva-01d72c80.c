
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_181d72c80(longlong *param_1)

{
  longlong *plVar1;
  float fVar2;
  undefined *puVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  code *pcVar7;
  longlong lVar8;
  longlong lVar9;
  undefined8 uVar10;
  undefined8 *puVar11;
  longlong *plVar12;
  undefined4 *puVar13;
  undefined4 *puVar14;
  ulonglong uVar15;
  float *pfVar16;
  undefined *puVar17;
  undefined4 uVar18;
  undefined *puVar19;
  undefined4 uVar20;
  double dVar21;
  undefined8 uStackX_10;
  undefined8 uStackX_18;
  longlong lStackX_20;
  undefined8 in_stack_fffffffffffffe98;
  undefined4 uVar23;
  undefined8 uVar22;
  undefined *in_stack_fffffffffffffea0;
  undefined *puStack_148;
  undefined8 uStack_140;
  undefined *puStack_138;
  float fStack_130;
  float fStack_12c;
  float fStack_128;
  undefined *puStack_118;
  undefined8 uStack_110;
  undefined *puStack_108;
  undefined *puStack_f8;
  longlong *plStack_f0;
  undefined **ppuStack_c0;
  undefined1 auStack_b8 [128];
  
  uVar23 = (undefined4)((ulonglong)in_stack_fffffffffffffe98 >> 0x20);
  uStack_140 = 0x5f2;
  puStack_148 = &UNK_182ff65e0;
  puStack_138 = &UNK_182ffed38;
  puStack_108 = &UNK_182ffed38;
  puStack_118 = &UNK_182ff65e0;
  uStack_110 = 0x5f2;
  pcVar7 = (code *)_EnterScopeInternalBudgetFlags___VProfScopeHelper__0A__0A___SAP6AXXZPEBDAEAUVProfBudgetGroupCallSite__AEBVCUtlSourceLocation___Z
                             (&UNK_182ffed50,0x1838199e8,&puStack_118);
  plVar4 = _DAT_184548848;
  if (_DAT_184549df8 != 0) {
    if (_DAT_184548848 != (longlong *)0x0) {
      (**(code **)*_DAT_184548848)(_DAT_184548848,&UNK_182ffed50);
      (**(code **)(*plVar4 + 0x10))(plVar4,param_1);
    }
    lVar8 = (**(code **)(*param_1 + 0xae0))(param_1,&uStackX_18);
    func_0x0001826a0870(param_1 + 0x165,uStackX_18);
    plVar1 = param_1 + 0x161;
    lVar9 = func_0x0001826a78b0((int)*plVar1,param_1[0x162]);
    uVar20 = 0xffffffff;
    if (lVar8 != lVar9) {
      lVar9 = func_0x000180e27e70(param_1);
      if (lVar9 != 0) {
        uVar10 = func_0x000180e27e70(param_1);
        cVar5 = FUN_1805f4950(uVar10,2);
        if (cVar5 != '\0') {
          puVar11 = (undefined8 *)FUN_180e1cb90(param_1);
          puStack_148 = (undefined *)*puVar11;
          fVar2 = *(float *)(puVar11 + 1);
          uVar15 = (ulonglong)puStack_148 >> 0x20;
          in_stack_fffffffffffffea0 = (undefined *)(double)SUB84(puStack_148,0);
          if (lVar8 == 0) {
            uStackX_10 = CONCAT44(uStackX_10._4_4_,0xffffffff);
          }
          else {
            uStackX_10 = CONCAT44(uStackX_10._4_4_,*(undefined4 *)(lVar8 + 0x60));
          }
          lVar9 = func_0x0001826a78b0((int)*plVar1,param_1[0x162]);
          if (lVar9 == 0) {
            uVar18 = 0xffffffff;
          }
          else {
            lVar9 = func_0x0001826a78b0((int)*plVar1,param_1[0x162]);
            uVar18 = *(undefined4 *)(lVar9 + 0x60);
          }
          uVar10 = func_0x000180e27e70(param_1);
          uVar22 = CONCAT44(uVar23,(undefined4)uStackX_10);
          FUN_180622270(uVar10,1,&UNK_182ffed80,uVar18,uVar22,in_stack_fffffffffffffea0,
                        (double)(float)uVar15,(double)fVar2);
          uVar23 = (undefined4)((ulonglong)uVar22 >> 0x20);
        }
      }
      uStackX_10 = func_0x0001826a78b0((int)*plVar1,param_1[0x162]);
      func_0x0001826a0870(plVar1,lVar8);
      if (lVar8 == 0) {
        if ((*(char *)(_DAT_1842ffbd8 + 0x58) != '\0') &&
           (cVar5 = (**(code **)(*param_1 + 0x538))(param_1), cVar5 != '\0')) {
          puVar11 = (undefined8 *)FUN_180e1cb90(param_1);
          puVar3 = (undefined *)*puVar11;
          fVar2 = *(float *)(puVar11 + 1);
          puVar11 = (undefined8 *)FUN_180e1f3d0(param_1,&lStackX_20);
          in_stack_fffffffffffffea0 = (undefined *)(double)fVar2;
          puVar19 = &UNK_1829c0fa6;
          if ((undefined *)*puVar11 != (undefined *)0x0) {
            puVar19 = (undefined *)*puVar11;
          }
          puVar17 = &UNK_1829c0fa6;
          if (*(undefined **)(param_1[2] + 0x18) != (undefined *)0x0) {
            puVar17 = *(undefined **)(param_1[2] + 0x18);
          }
          dVar21 = (double)(float)((ulonglong)puVar3 >> 0x20);
          puStack_148 = puVar3;
          Warning(&UNK_182ffedc0,puVar17,puVar19,(double)SUB84(puVar3,0),dVar21,
                  in_stack_fffffffffffffea0);
          uVar23 = (undefined4)((ulonglong)dVar21 >> 0x20);
        }
      }
      else {
        param_1[0x163] = *plVar1;
        param_1[0x164] = param_1[0x162];
      }
      (**(code **)(*param_1 + 0xab8))(param_1,lVar8,uStackX_10);
    }
    lVar8 = func_0x0001805eef70();
    if ((lVar8 == 0) || (lVar8 = func_0x0001805eef70(), *(char *)(lVar8 + 0x11) != '\0')) {
      FUN_181d41650(param_1);
    }
    else {
      uVar10 = func_0x0001805eef70();
      puStack_f8 = &UNK_183006d10;
      ppuStack_c0 = &puStack_f8;
      plStack_f0 = param_1;
      FUN_1805e9ff0(uVar10,param_1,&puStack_f8);
      if (ppuStack_c0 != (undefined **)0x0) {
        (**(code **)(*ppuStack_c0 + 0x20))
                  (ppuStack_c0,
                   CONCAT71((int7)((ulonglong)&puStack_f8 >> 8),ppuStack_c0 != &puStack_f8));
      }
    }
    lVar8 = func_0x000180e27e90(param_1);
    if (((lVar8 == 0) ||
        (plVar12 = (longlong *)func_0x0001805f2c70(lVar8), plVar12 == (longlong *)0x0)) ||
       (iVar6 = (**(code **)(*plVar12 + 0x18))(plVar12), iVar6 != 2)) {
      puVar13 = (undefined4 *)0x0;
    }
    else {
      puVar13 = (undefined4 *)FUN_182166cb0(param_1,0,0);
    }
    puVar14 = (undefined4 *)0x0;
    if (param_1[0x168] == _DAT_184397850) {
      puVar14 = (undefined4 *)param_1[0x167];
    }
    if (puVar13 != puVar14) {
      lVar8 = func_0x000180e27e70(param_1);
      if (lVar8 != 0) {
        uVar10 = func_0x000180e27e70(param_1);
        cVar5 = FUN_1805f4950(uVar10,2);
        if (cVar5 != '\0') {
          puVar11 = (undefined8 *)FUN_180e1cb90(param_1);
          puStack_148 = (undefined *)*puVar11;
          fVar2 = *(float *)(puVar11 + 1);
          uVar15 = (ulonglong)puStack_148 >> 0x20;
          in_stack_fffffffffffffea0 = (undefined *)(double)SUB84(puStack_148,0);
          if (puVar13 == (undefined4 *)0x0) {
            uVar18 = 0xffffffff;
          }
          else {
            uVar18 = *puVar13;
          }
          if ((param_1[0x168] == _DAT_184397850) &&
             ((undefined4 *)param_1[0x167] != (undefined4 *)0x0)) {
            uVar20 = *(undefined4 *)param_1[0x167];
          }
          uVar10 = func_0x000180e27e70(param_1);
          FUN_180622270(uVar10,1,&UNK_182ffee00,uVar20,CONCAT44(uVar23,uVar18),
                        in_stack_fffffffffffffea0,(double)(float)uVar15,(double)fVar2);
        }
      }
      param_1[0x167] = (longlong)puVar13;
      lVar8 = 0;
      if (puVar13 != (undefined4 *)0x0) {
        lVar8 = _DAT_184397850;
      }
      param_1[0x168] = lVar8;
    }
    if ((((byte)(*(char *)((longlong)param_1 + 0x2f1) - 1U) < 2) &&
        (cVar5 = func_0x000180a27670(*(undefined4 *)(param_1[2] + 0x38)), cVar5 == '\0')) &&
       (func_0x000180f8b7f0(_DAT_183dee948,&lStackX_20,3), lStackX_20 != 0)) {
      lVar8 = lStackX_20 + 0x10;
      lVar9 = func_0x0001826a78b0((int)*plVar1,param_1[0x162]);
      if (lVar9 == 0) {
        uVar10 = func_0x000180e27e70(param_1);
        iVar6 = func_0x0001805f2c20(uVar10);
        uVar23 = (undefined4)((ulonglong)in_stack_fffffffffffffea0 >> 0x20);
        if (iVar6 == 0) {
          if (*(char *)(_DAT_1842ffbe8 + 0x58) == '\0') {
            uVar10 = FUN_180e1cb90(param_1);
            FUN_182107060(lVar8,uVar10,&UNK_182b0984c,0);
          }
          else if (_DAT_184549df8 != 0) {
            uVar15 = func_0x0001805d5490(auStack_b8,_DAT_18388eb20 * _DAT_1829d7330 + _DAT_182b06c00
                                         ,_DAT_18388eb20,_DAT_1829d7390);
            uStackX_10 = CONCAT44(uStackX_10._4_4_,*(undefined4 *)((longlong)param_1 + 0xb6c));
            uVar10 = FUN_180e1cb90(param_1);
            in_stack_fffffffffffffea0 = (undefined *)CONCAT44(uVar23,_DAT_182abe170);
            lVar9 = FUN_1826a89d0(_DAT_184549df8,uVar10,&uStackX_10,1,&puStack_148,
                                  in_stack_fffffffffffffea0,uVar15);
            if (lVar9 != 0) {
              pfVar16 = (float *)FUN_180e1cb90(param_1);
              in_stack_fffffffffffffea0 = &UNK_182b0984c;
              fStack_128 = pfVar16[2] + 0.0;
              fStack_12c = pfVar16[1] + 0.0;
              fStack_130 = *pfVar16 + _DAT_1829d7388;
              FUN_182107170(lVar8,&fStack_130,0,&puStack_148,0,&UNK_182b0984c,
                            uVar15 & 0xffffffff00000000);
            }
          }
        }
      }
      else {
        uVar10 = func_0x0001826a78b0((int)*plVar1,param_1[0x162]);
        in_stack_fffffffffffffea0 =
             (undefined *)((ulonglong)in_stack_fffffffffffffea0 & 0xffffffff00000000);
        FUN_182106ee0(lVar8,uVar10,&UNK_182b12370,1,5,in_stack_fffffffffffffea0);
      }
      if ((param_1[0x168] == _DAT_184397850) && (param_1[0x167] != 0)) {
        FUN_182106fe0(lVar8,param_1[0x167],&UNK_182b12370,1,5,
                      (ulonglong)in_stack_fffffffffffffea0 & 0xffffffff00000000);
      }
    }
    if (plVar4 != (longlong *)0x0) {
      (**(code **)(*plVar4 + 8))(plVar4);
    }
  }
  (*pcVar7)();
  return;
}

