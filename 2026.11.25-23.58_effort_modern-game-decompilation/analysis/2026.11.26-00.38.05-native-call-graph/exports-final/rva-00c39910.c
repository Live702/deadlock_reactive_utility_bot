
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined1 FUN_180c39910(float *param_1,longlong *param_2,float param_3,undefined1 param_4)

{
  longlong *plVar1;
  char cVar2;
  undefined1 uVar3;
  float *pfVar4;
  longlong lVar5;
  undefined *puVar6;
  undefined8 *puVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  float fVar10;
  float fVar11;
  float fVar12;
  float fVar13;
  float fVar14;
  float fVar15;
  float fVar16;
  float fVar17;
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
  
  pplStack_d8 = &plStackX_10;
  auStackX_18[0] = 0xffffff00;
  puStack_d0 = auStackX_20;
  puStack_c8 = auStackX_18;
  puStack_c0 = auStackX_8;
  auStackX_8[0] = 0xff0000ff;
  plStackX_10 = param_2;
  auStackX_20[0] = param_4;
  pfVar4 = (float *)FUN_180e1cb90(param_2);
  plVar1 = plStackX_10;
  lVar5 = (**(code **)(*plStackX_10 + 0x228))(plStackX_10);
  puVar9 = (undefined8 *)&DAT_1829c8cb0;
  if (lVar5 == 0) {
    puVar6 = &DAT_1829c8cb0;
  }
  else {
    uVar8 = (**(code **)(*plVar1 + 0x228))(plVar1);
    puVar6 = (undefined *)func_0x000181db12a0(uVar8);
  }
  plVar1 = plStackX_10;
  fVar11 = *(float *)(puVar6 + 8) * 0.0;
  fStack_120 = *(float *)(puVar6 + 8) + pfVar4[2];
  uStack_128 = CONCAT44(fVar11 + pfVar4[1],fVar11 + *pfVar4);
  if (((plStackX_10 == (longlong *)0x0) ||
      (cVar2 = (**(code **)(*plStackX_10 + 0x538))(plStackX_10), cVar2 == '\0')) ||
     (cVar2 = (**(code **)(*plVar1 + 0xcd8))(plVar1), cVar2 != '\0')) {
    plVar1 = plStackX_10;
    lVar5 = (**(code **)(*plStackX_10 + 0x228))(plStackX_10);
    if (lVar5 == 0) {
      puVar7 = (undefined8 *)&DAT_1829c8cb0;
    }
    else {
      uVar8 = (**(code **)(*plVar1 + 0x228))(plVar1);
      puVar7 = (undefined8 *)func_0x000181db12b0(uVar8);
    }
    plVar1 = plStackX_10;
    uStack_f8 = *puVar7;
    fStack_f0 = *(float *)(puVar7 + 1);
    lVar5 = (**(code **)(*plStackX_10 + 0x228))(plStackX_10);
    if (lVar5 != 0) {
      uVar8 = (**(code **)(*plVar1 + 0x228))(plVar1);
      puVar9 = (undefined8 *)func_0x000181db12a0(uVar8);
    }
    uStack_e8 = *puVar9;
    fStack_e0 = *(float *)(puVar9 + 1);
    fVar11 = (float)uStack_e8 - (float)uStack_f8;
    fVar10 = (float)((ulonglong)uStack_e8 >> 0x20) - uStack_f8._4_4_;
    if (fVar11 <= fVar10) {
      fVar11 = fVar10;
    }
    fVar11 = fVar11 * _DAT_1829d7330;
  }
  else {
    fVar11 = (float)FUN_180b78700(plVar1);
    puVar9 = (undefined8 *)(**(code **)(*plVar1 + 0x5c8))(plVar1,&uStack_e8);
    uStack_128 = *puVar9;
    fStack_120 = *(float *)(puVar9 + 1);
  }
  fVar10 = fStack_120;
  fVar14 = uStack_128._4_4_ - param_1[1];
  fVar13 = (float)uStack_128 - *param_1;
  fVar15 = (float)uStack_128 - fVar11 * 0.0;
  fVar16 = uStack_128._4_4_ - fVar11 * 0.0;
  fStack_130 = 0.0;
  fVar17 = fStack_120 - fVar11;
  fVar12 = fVar14 * fVar14 + 0.0 + fVar13 * fVar13;
  fStack_138 = fVar13;
  fStack_134 = fVar14;
  if (fVar12 < 0.0) {
    fVar12 = (float)FUN_1828dc018(fVar12);
  }
  else {
    fVar12 = SQRT(fVar12);
  }
  if ((fVar12 < _DAT_1829d72ec) || (_DAT_1829d73f0 < fVar12)) {
    if (fVar12 == 0.0) {
      fStack_138 = 0.0;
      fStack_134 = 0.0;
      fVar12 = 0.0;
    }
    else {
      FUN_1825d1130(&fStack_138);
      fVar12 = fStack_130;
      fVar10 = fStack_120;
    }
  }
  else {
    fVar12 = _DAT_1829d7354 / fVar12;
    fStack_138 = fVar12 * fVar13;
    fStack_134 = fVar12 * fVar14;
    fStack_130 = fVar12 * 0.0;
    fVar12 = fStack_130;
  }
  fVar13 = fStack_134 - fVar12 * 0.0;
  fVar14 = fVar12 * 0.0 - fStack_138;
  fVar12 = fStack_138 * 0.0 - fStack_134 * 0.0;
  fStack_108 = fVar13 * fVar11 * param_3 + fVar15;
  fStack_104 = fVar14 * fVar11 * param_3 + fVar16;
  fStack_100 = fVar12 * fVar11 * param_3 + fVar17;
  fStack_118 = (float)((uint)fVar13 ^ _DAT_1829d74a0) * fVar11 * param_3 + fVar15;
  fStack_114 = (float)((uint)fVar14 ^ _DAT_1829d74a0) * fVar11 * param_3 + fVar16;
  fStack_110 = (float)((uint)fVar12 ^ _DAT_1829d74a0) * fVar11 * param_3 + fVar17;
  if (*(char *)(_DAT_183d4eae8 + 0x58) != '\0') {
    fStack_e0 = param_1[2];
    uStack_f8 = uStack_128;
    uStack_e8 = *(undefined8 *)param_1;
    fStack_f0 = fVar10;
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
  cVar2 = FUN_180c39670(param_1,&uStack_128,plStackX_10,auStackX_20[0]);
  if ((cVar2 == '\0') &&
     (cVar2 = FUN_180c39670(param_1,&fStack_118,plStackX_10,auStackX_20[0]), cVar2 == '\0')) {
    cVar2 = FUN_180c39670(param_1,&fStack_108,plStackX_10,auStackX_20[0]);
    uVar3 = 0;
    if (cVar2 == '\0') goto LAB_180c39dd8;
  }
  uVar3 = 1;
LAB_180c39dd8:
  return uVar3;
}

