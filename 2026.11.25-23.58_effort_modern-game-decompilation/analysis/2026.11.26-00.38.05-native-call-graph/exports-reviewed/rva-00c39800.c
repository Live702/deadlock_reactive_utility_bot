
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined1 FUN_180c39800(float *param_1,longlong *param_2,undefined4 param_3)

{
  float fVar1;
  longlong *plVar2;
  undefined1 uVar3;
  char cVar4;
  float *pfVar5;
  longlong lVar6;
  undefined *puVar7;
  undefined8 *puVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  undefined8 uVar11;
  float fVar12;
  float fVar13;
  float fVar14;
  float fVar15;
  float fVar16;
  float fVar17;
  float fVar18;
  float fVar19;
  undefined8 uStackX_10;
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
  undefined8 *puStack_d8;
  undefined1 *puStack_d0;
  undefined4 *puStack_c8;
  undefined4 *puStack_c0;
  undefined8 uStack_40;
  undefined1 auStack_38 [16];
  
  fVar1 = _DAT_1829d7354;
  switch(param_3) {
  default:
    return 1;
  case 1:
    uStack_40 = 0x180c39865;
    uVar9 = (**(code **)(*param_2 + 0x5c8))(param_2,auStack_38 + 0x20);
    break;
  case 2:
    uStack_40 = 0x180c39892;
    uVar9 = (**(code **)(*param_2 + 0x5c8))(param_2,auStack_38 + 0x20);
    uStack_40 = 0x180c398a3;
    uVar3 = FUN_180c39670(param_1,uVar9,param_2,1);
    return uVar3;
  case 3:
    uStack_40 = 0x180c398bf;
    uVar9 = (**(code **)(*param_2 + 0x2c8))(param_2,auStack_38 + 0x20);
    break;
  case 4:
    uStack_40 = 0x180c398d2;
    uVar9 = (**(code **)(*param_2 + 0x2c8))(param_2,auStack_38 + 0x20);
    uVar11 = 1;
    goto LAB_180c39868;
  case 5:
    auStackX_20[0] = 0;
    goto LAB_180c39835;
  case 6:
    auStackX_20[0] = 1;
LAB_180c39835:
    puStack_d8 = &uStackX_10;
    auStackX_18[0] = 0xffffff00;
    puStack_d0 = auStackX_20;
    puStack_c8 = auStackX_18;
    puStack_c0 = auStackX_18 + -4;
    uStackX_10 = param_2;
    pfVar5 = (float *)FUN_180e1cb90(param_2);
    plVar2 = uStackX_10;
    lVar6 = (**(code **)(*uStackX_10 + 0x228))(uStackX_10);
    puVar10 = (undefined8 *)&DAT_1829c8cb0;
    if (lVar6 == 0) {
      puVar7 = &DAT_1829c8cb0;
    }
    else {
      uVar9 = (**(code **)(*plVar2 + 0x228))(plVar2);
      puVar7 = (undefined *)func_0x000181db12a0(uVar9);
    }
    plVar2 = uStackX_10;
    fVar13 = *(float *)(puVar7 + 8) * 0.0;
    fStack_120 = *(float *)(puVar7 + 8) + pfVar5[2];
    uStack_128 = CONCAT44(fVar13 + pfVar5[1],fVar13 + *pfVar5);
    if (((uStackX_10 == (longlong *)0x0) ||
        (cVar4 = (**(code **)(*uStackX_10 + 0x538))(uStackX_10), cVar4 == '\0')) ||
       (cVar4 = (**(code **)(*plVar2 + 0xcd8))(plVar2), cVar4 != '\0')) {
      plVar2 = uStackX_10;
      lVar6 = (**(code **)(*uStackX_10 + 0x228))(uStackX_10);
      if (lVar6 == 0) {
        puVar8 = (undefined8 *)&DAT_1829c8cb0;
      }
      else {
        uVar9 = (**(code **)(*plVar2 + 0x228))(plVar2);
        puVar8 = (undefined8 *)func_0x000181db12b0(uVar9);
      }
      plVar2 = uStackX_10;
      uStack_f8 = *puVar8;
      fStack_f0 = *(float *)(puVar8 + 1);
      lVar6 = (**(code **)(*uStackX_10 + 0x228))(uStackX_10);
      if (lVar6 != 0) {
        uVar9 = (**(code **)(*plVar2 + 0x228))(plVar2);
        puVar10 = (undefined8 *)func_0x000181db12a0(uVar9);
      }
      uStack_e8 = *puVar10;
      fStack_e0 = *(float *)(puVar10 + 1);
      fVar13 = (float)uStack_e8 - (float)uStack_f8;
      fVar12 = (float)((ulonglong)uStack_e8 >> 0x20) - uStack_f8._4_4_;
      if (fVar13 <= fVar12) {
        fVar13 = fVar12;
      }
      fVar13 = fVar13 * _DAT_1829d7330;
    }
    else {
      fVar13 = (float)FUN_180b78700(plVar2);
      puVar10 = (undefined8 *)(**(code **)(*plVar2 + 0x5c8))(plVar2,&uStack_e8);
      uStack_128 = *puVar10;
      fStack_120 = *(float *)(puVar10 + 1);
    }
    fVar12 = fStack_120;
    fVar16 = uStack_128._4_4_ - param_1[1];
    fVar15 = (float)uStack_128 - *param_1;
    fVar17 = (float)uStack_128 - fVar13 * 0.0;
    fVar18 = uStack_128._4_4_ - fVar13 * 0.0;
    fStack_130 = 0.0;
    fVar19 = fStack_120 - fVar13;
    fVar14 = fVar16 * fVar16 + 0.0 + fVar15 * fVar15;
    fStack_138 = fVar15;
    fStack_134 = fVar16;
    if (fVar14 < 0.0) {
      fVar14 = (float)FUN_1828dc018(fVar14);
    }
    else {
      fVar14 = SQRT(fVar14);
    }
    if ((fVar14 < _DAT_1829d72ec) || (_DAT_1829d73f0 < fVar14)) {
      if (fVar14 == 0.0) {
        fStack_138 = 0.0;
        fStack_134 = 0.0;
        fVar14 = 0.0;
      }
      else {
        FUN_1825d1130(&fStack_138);
        fVar14 = fStack_130;
        fVar12 = fStack_120;
      }
    }
    else {
      fVar14 = _DAT_1829d7354 / fVar14;
      fStack_138 = fVar14 * fVar15;
      fStack_134 = fVar14 * fVar16;
      fStack_130 = fVar14 * 0.0;
      fVar14 = fStack_130;
    }
    fVar15 = fStack_134 - fVar14 * 0.0;
    fVar16 = fVar14 * 0.0 - fStack_138;
    fVar14 = fStack_138 * 0.0 - fStack_134 * 0.0;
    fStack_108 = fVar15 * fVar13 * fVar1 + fVar17;
    fStack_104 = fVar16 * fVar13 * fVar1 + fVar18;
    fStack_100 = fVar14 * fVar13 * fVar1 + fVar19;
    fStack_118 = (float)((uint)fVar15 ^ _DAT_1829d74a0) * fVar13 * fVar1 + fVar17;
    fStack_114 = (float)((uint)fVar16 ^ _DAT_1829d74a0) * fVar13 * fVar1 + fVar18;
    fStack_110 = (float)((uint)fVar14 ^ _DAT_1829d74a0) * fVar13 * fVar1 + fVar19;
    if (*(char *)(_DAT_183d4eae8 + 0x58) != '\0') {
      fStack_e0 = param_1[2];
      uStack_f8 = uStack_128;
      uStack_e8 = *(undefined8 *)param_1;
      fStack_f0 = fVar12;
      FUN_180c0d6a0(&puStack_d8,&uStack_e8,&uStack_f8);
      uStack_e8 = CONCAT44(fStack_114,fStack_118);
      uStack_f8 = *(undefined8 *)param_1;
      fStack_e0 = fStack_110;
      fStack_f0 = param_1[2];
      FUN_180c0d6a0(&puStack_d8,&uStack_f8,&uStack_e8);
      uStack_e8 = CONCAT44(fStack_104,fStack_108);
      uStack_f8 = *(undefined8 *)param_1;
      fStack_e0 = fStack_100;
      fStack_f0 = param_1[2];
      FUN_180c0d6a0(&puStack_d8,&uStack_f8,&uStack_e8);
    }
    cVar4 = FUN_180c39670(param_1,&uStack_128,uStackX_10,auStackX_20[0]);
    if (((cVar4 == '\0') &&
        (cVar4 = FUN_180c39670(param_1,&fStack_118,uStackX_10,auStackX_20[0]), cVar4 == '\0')) &&
       (cVar4 = FUN_180c39670(param_1,&fStack_108,uStackX_10,auStackX_20[0]), cVar4 == '\0')) {
      return 0;
    }
    return 1;
  }
  uVar11 = 0;
LAB_180c39868:
  uStack_40 = 0x180c39876;
  uVar3 = FUN_180c39670(param_1,uVar9,param_2,uVar11);
  return uVar3;
}

