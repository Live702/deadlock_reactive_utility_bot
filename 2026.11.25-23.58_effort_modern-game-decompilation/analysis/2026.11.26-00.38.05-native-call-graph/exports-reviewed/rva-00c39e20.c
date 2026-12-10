
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined1 FUN_180c39e20(float *param_1,longlong *param_2,undefined1 param_3)

{
  float fVar1;
  longlong *plVar2;
  char cVar3;
  undefined1 uVar4;
  float *pfVar5;
  longlong lVar6;
  undefined *puVar7;
  undefined8 *puVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  float fVar11;
  float fVar12;
  float fVar13;
  float fVar14;
  float fVar15;
  float fVar16;
  float fVar17;
  float fVar18;
  undefined4 auStackX_8 [2];
  longlong *plStackX_10;
  undefined4 auStackX_18 [2];
  undefined1 auStackX_20 [8];
  float fStack_138;
  float fStack_134;
  float fStack_130;
  undefined8 uStack_128;
  float fStack_120;
  float fStack_118;
  float fStack_114;
  float fStack_110;
  float fStack_108;
  float fStack_104;
  float fStack_100;
  undefined8 uStack_f8;
  float fStack_f0;
  undefined8 uStack_e8;
  float fStack_e0;
  longlong **pplStack_d8;
  undefined1 *puStack_d0;
  undefined4 *puStack_c8;
  undefined4 *puStack_c0;
  
  fVar1 = _DAT_1829d7354;
  pplStack_d8 = &plStackX_10;
  auStackX_18[0] = 0xffffff00;
  puStack_d0 = auStackX_20;
  puStack_c8 = auStackX_18;
  puStack_c0 = auStackX_8;
  auStackX_8[0] = 0xff0000ff;
  plStackX_10 = param_2;
  auStackX_20[0] = param_3;
  pfVar5 = (float *)FUN_180e1cb90(param_2);
  plVar2 = plStackX_10;
  lVar6 = (**(code **)(*plStackX_10 + 0x228))(plStackX_10);
  puVar10 = (undefined8 *)&DAT_1829c8cb0;
  if (lVar6 == 0) {
    puVar7 = &DAT_1829c8cb0;
  }
  else {
    uVar9 = (**(code **)(*plVar2 + 0x228))(plVar2);
    puVar7 = (undefined *)func_0x000181db12a0(uVar9);
  }
  plVar2 = plStackX_10;
  fVar12 = *(float *)(puVar7 + 8) * 0.0;
  fStack_120 = *(float *)(puVar7 + 8) + pfVar5[2];
  uStack_128 = CONCAT44(fVar12 + pfVar5[1],fVar12 + *pfVar5);
  if (((plStackX_10 == (longlong *)0x0) ||
      (cVar3 = (**(code **)(*plStackX_10 + 0x538))(plStackX_10), cVar3 == '\0')) ||
     (cVar3 = (**(code **)(*plVar2 + 0xcd8))(plVar2), cVar3 != '\0')) {
    plVar2 = plStackX_10;
    lVar6 = (**(code **)(*plStackX_10 + 0x228))(plStackX_10);
    if (lVar6 == 0) {
      puVar8 = (undefined8 *)&DAT_1829c8cb0;
    }
    else {
      uVar9 = (**(code **)(*plVar2 + 0x228))(plVar2);
      puVar8 = (undefined8 *)func_0x000181db12b0(uVar9);
    }
    plVar2 = plStackX_10;
    uStack_f8 = *puVar8;
    fStack_f0 = *(float *)(puVar8 + 1);
    lVar6 = (**(code **)(*plStackX_10 + 0x228))(plStackX_10);
    if (lVar6 != 0) {
      uVar9 = (**(code **)(*plVar2 + 0x228))(plVar2);
      puVar10 = (undefined8 *)func_0x000181db12a0(uVar9);
    }
    uStack_e8 = *puVar10;
    fStack_e0 = *(float *)(puVar10 + 1);
    fVar12 = (float)uStack_e8 - (float)uStack_f8;
    fVar11 = (float)((ulonglong)uStack_e8 >> 0x20) - uStack_f8._4_4_;
    if (fVar12 <= fVar11) {
      fVar12 = fVar11;
    }
    fVar12 = fVar12 * _DAT_1829d7330;
  }
  else {
    fVar12 = (float)FUN_180b78700(plVar2);
    puVar10 = (undefined8 *)(**(code **)(*plVar2 + 0x5c8))(plVar2,&uStack_e8);
    uStack_128 = *puVar10;
    fStack_120 = *(float *)(puVar10 + 1);
  }
  fVar11 = fStack_120;
  fVar15 = uStack_128._4_4_ - param_1[1];
  fVar14 = (float)uStack_128 - *param_1;
  fVar16 = (float)uStack_128 - fVar12 * 0.0;
  fVar17 = uStack_128._4_4_ - fVar12 * 0.0;
  fStack_130 = 0.0;
  fVar18 = fStack_120 - fVar12;
  fVar13 = fVar15 * fVar15 + 0.0 + fVar14 * fVar14;
  fStack_138 = fVar14;
  fStack_134 = fVar15;
  if (fVar13 < 0.0) {
    fVar13 = (float)FUN_1828dc018(fVar13);
  }
  else {
    fVar13 = SQRT(fVar13);
  }
  if ((fVar13 < _DAT_1829d72ec) || (_DAT_1829d73f0 < fVar13)) {
    if (fVar13 == 0.0) {
      fStack_138 = 0.0;
      fStack_134 = 0.0;
      fVar13 = 0.0;
    }
    else {
      FUN_1825d1130(&fStack_138);
      fVar13 = fStack_130;
      fVar11 = fStack_120;
    }
  }
  else {
    fVar13 = _DAT_1829d7354 / fVar13;
    fStack_138 = fVar13 * fVar14;
    fStack_134 = fVar13 * fVar15;
    fStack_130 = fVar13 * 0.0;
    fVar13 = fStack_130;
  }
  fVar14 = fStack_134 - fVar13 * 0.0;
  fVar15 = fVar13 * 0.0 - fStack_138;
  fVar13 = fStack_138 * 0.0 - fStack_134 * 0.0;
  fStack_108 = fVar14 * fVar12 * fVar1 + fVar16;
  fStack_104 = fVar15 * fVar12 * fVar1 + fVar17;
  fStack_100 = fVar13 * fVar12 * fVar1 + fVar18;
  fStack_118 = (float)((uint)fVar14 ^ _DAT_1829d74a0) * fVar12 * fVar1 + fVar16;
  fStack_114 = (float)((uint)fVar15 ^ _DAT_1829d74a0) * fVar12 * fVar1 + fVar17;
  fStack_110 = (float)((uint)fVar13 ^ _DAT_1829d74a0) * fVar12 * fVar1 + fVar18;
  if (*(char *)(_DAT_183d4eae8 + 0x58) != '\0') {
    fStack_e0 = param_1[2];
    uStack_f8 = uStack_128;
    uStack_e8 = *(undefined8 *)param_1;
    fStack_f0 = fVar11;
    FUN_180c0d6a0(&pplStack_d8,&uStack_e8,&uStack_f8);
    uStack_e8 = CONCAT44(fStack_114,fStack_118);
    uStack_f8 = *(undefined8 *)param_1;
    fStack_e0 = fStack_110;
    fStack_f0 = param_1[2];
    FUN_180c0d6a0(&pplStack_d8,&uStack_f8,&uStack_e8);
    uStack_e8 = CONCAT44(fStack_104,fStack_108);
    uStack_f8 = *(undefined8 *)param_1;
    fStack_e0 = fStack_100;
    fStack_f0 = param_1[2];
    FUN_180c0d6a0(&pplStack_d8,&uStack_f8,&uStack_e8);
  }
  cVar3 = FUN_180c39670(param_1,&uStack_128,plStackX_10,auStackX_20[0]);
  if ((cVar3 == '\0') &&
     (cVar3 = FUN_180c39670(param_1,&fStack_118,plStackX_10,auStackX_20[0]), cVar3 == '\0')) {
    cVar3 = FUN_180c39670(param_1,&fStack_108,plStackX_10,auStackX_20[0]);
    uVar4 = 0;
    if (cVar3 == '\0') goto LAB_180c39dd8;
  }
  uVar4 = 1;
LAB_180c39dd8:
  return uVar4;
}

