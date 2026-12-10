
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180609ff0(longlong *param_1)

{
  uint uVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  char cVar4;
  undefined4 uVar5;
  undefined8 in_RAX;
  undefined4 *puVar6;
  undefined4 extraout_var;
  code *pcVar7;
  longlong lVar8;
  undefined8 *puVar9;
  undefined4 extraout_var_00;
  ulonglong uVar10;
  undefined8 uVar11;
  float fVar12;
  undefined1 auStackX_8 [8];
  undefined1 auStackX_10 [8];
  ulonglong auStack_b0 [3];
  undefined4 uStack_98;
  undefined4 uStack_94;
  undefined4 uStack_90;
  undefined4 uStack_8c;
  undefined2 uStack_88;
  undefined4 uStack_86;
  undefined2 uStack_82;
  undefined1 uStack_80;
  byte bStack_7f;
  undefined1 uStack_78;
  longlong *plStack_68;
  ulonglong uStack_60;
  undefined8 uStack_58;
  float fStack_50;
  undefined4 uStack_48;
  undefined4 uStack_44;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  undefined *puStack_38;
  
  uVar2 = rdtsc();
  puVar6 = (undefined4 *)func_0x00018024f810(auStackX_8);
  FUN_180e31890(param_1,*puVar6,0);
  (**(code **)(*param_1 + 0xce0))(param_1);
  uVar11 = 0;
  uStack_60 = 0;
  uStack_58 = 0;
  plStack_68 = param_1;
  fStack_50 = (float)func_0x00018026b910(0x183bca790);
  if (0.0 < fStack_50) {
    uVar3 = rdtsc();
    uStack_60 = CONCAT44(extraout_var,(int)uVar3) | uVar3 & 0xffffffff00000000;
  }
  puStack_38 = &UNK_182b043e0;
  uStack_48 = 0x82b042d0;
  uStack_44 = 1;
  uStack_40 = 0x8da;
  uStack_3c = 0;
  pcVar7 = (code *)_EnterScopeInternalBudgetFlags___VProfScopeHelper__0A__0A___SAP6AXXZPEBDAEAUVProfBudgetGroupCallSite__AEBVCUtlSourceLocation___Z
                             (&UNK_182b043f0,0x1836eedd0,&uStack_48);
  uStack_80 = func_0x000181da0db0(param_1 + 0xc2);
  bStack_7f = bStack_7f & 0xc9 | 0x49;
  uVar5 = 0xffffffff;
  auStack_b0[1] = 0;
  auStack_b0[2] = 0;
  auStack_b0[0] = param_1[0x21e] | 0x80000;
  uStack_94 = 0xffffffff;
  uStack_8c = 0xffffffff;
  uStack_86 = 0xffff0000;
  uStack_82 = 0xf00;
  uStack_78 = 0;
  uStack_98 = func_0x000181c51f70(param_1);
  uStack_88 = FUN_181c5e4d0(param_1);
  lVar8 = (**(code **)(*param_1 + 0x228))(param_1);
  if ((lVar8 == 0) ||
     (lVar8 = (**(code **)(*param_1 + 0x228))(param_1), (*(byte *)(lVar8 + 0x5a) & 4) == 0)) {
    uVar1 = *(uint *)((longlong)param_1 + 0x3ec);
    if ((uVar1 != 0xffffffff) && (_DAT_1839cbf50 != 0)) {
      if (((uVar1 == 0xfffffffe) ||
          (lVar8 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar1 & 0x7fff) >> 9) * 8),
          lVar8 == 0)) ||
         (puVar9 = (undefined8 *)((ulonglong)(uVar1 & 0x1ff) * 0x70 + lVar8),
         puVar9 == (undefined8 *)0x0)) {
        puVar9 = (undefined8 *)0x0;
      }
      else if (*(uint *)(puVar9 + 2) != uVar1) {
        puVar9 = (undefined8 *)0x0;
      }
      if (puVar9 != (undefined8 *)0x0) {
        uVar11 = *puVar9;
      }
    }
    uVar5 = func_0x000181c51f70(uVar11);
  }
  uStack_90 = uVar5;
  func_0x000181dbdfc0(auStack_b0);
  func_0x000181d940c0(auStackX_8);
  cVar4 = (**(code **)(*param_1 + 0xbc0))(param_1);
  FUN_181ee7fd0(param_1,cVar4);
  if (cVar4 == '\0') {
    FUN_180611370(param_1);
    DAT_183bceee0 = cVar4;
    (**(code **)(*param_1 + 0xb98))(param_1);
    func_0x000180e31b30(param_1,*(undefined4 *)(_DAT_183823e00 + 0x30));
  }
  else {
    puVar6 = (undefined4 *)func_0x00018024f810(auStackX_10,_DAT_1829d73f8);
    *(undefined4 *)(param_1 + 0x1e0) = *puVar6;
  }
  (**(code **)(*param_1 + 0xbc8))(param_1,cVar4);
  func_0x000181d944e0(auStackX_8);
  (*pcVar7)();
  FUN_1805d7850(&plStack_68);
  uVar3 = rdtsc();
  uVar10 = Plat_CPUTickFrequency();
  fVar12 = (float)((_DAT_1829d7378 / (double)uVar10) *
                  (double)((CONCAT44(extraout_var_00,(int)uVar3) | uVar3 & 0xffffffff00000000) -
                          (CONCAT44((int)((ulonglong)in_RAX >> 0x20),(int)uVar2) |
                          uVar2 & 0xffffffff00000000)));
  *(float *)(param_1 + 0x220) = fVar12;
  _DAT_1836eed30 = _DAT_1836eed30 + 1;
  _DAT_1836eed2c = _DAT_1836eed2c + fVar12;
  return;
}

