
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

float * FUN_1808036d0(longlong param_1,float *param_2,undefined8 *param_3,longlong *param_4,
                     char param_5)

{
  uint uVar1;
  float fVar2;
  code *pcVar3;
  longlong *plVar4;
  float fVar5;
  undefined4 uVar6;
  float fVar7;
  float fVar8;
  char cVar9;
  undefined2 uVar10;
  int iVar11;
  int iVar12;
  undefined4 uVar13;
  longlong lVar14;
  float *pfVar15;
  undefined8 uVar16;
  float *pfVar17;
  undefined8 uVar18;
  uint uVar19;
  undefined8 *puVar20;
  longlong lVar21;
  int iVar22;
  float fVar23;
  float fVar24;
  float fVar25;
  float fVar26;
  float fVar27;
  undefined4 auStackX_8 [2];
  float fStack_368;
  float fStack_364;
  float fStack_360;
  float fStack_358;
  float fStack_354;
  float fStack_350;
  undefined *puStack_348;
  undefined8 uStack_340;
  ulonglong uStack_338;
  undefined8 uStack_330;
  undefined8 uStack_328;
  undefined8 uStack_320;
  undefined4 uStack_318;
  undefined4 uStack_314;
  undefined1 uStack_310;
  byte bStack_30f;
  undefined1 uStack_308;
  undefined *puStack_2f8;
  undefined8 uStack_2f0;
  undefined8 uStack_2e8;
  undefined8 uStack_2e0;
  undefined8 uStack_2d8;
  undefined8 uStack_2d0;
  undefined4 uStack_2c8;
  undefined4 uStack_2c4;
  undefined1 uStack_2c0;
  byte bStack_2bf;
  undefined1 uStack_2b8;
  undefined1 auStack_2a8 [16];
  undefined1 aauStack_298 [2] [16];
  undefined1 uStack_270;
  undefined1 auStack_268 [8];
  longlong *plStack_260;
  undefined1 auStack_238 [32];
  undefined8 uStack_218;
  undefined8 uStack_210;
  undefined8 uStack_208;
  undefined4 uStack_200;
  undefined4 uStack_1fc;
  undefined4 uStack_1f8;
  undefined4 uStack_1f4;
  undefined8 uStack_1b8;
  undefined1 auStack_1a8 [12];
  undefined1 auStack_19c [12];
  undefined1 auStack_190 [24];
  undefined1 auStack_178 [48];
  undefined1 auStack_148 [32];
  undefined8 uStack_128;
  undefined8 uStack_120;
  undefined8 uStack_118;
  undefined4 uStack_110;
  undefined4 uStack_10c;
  undefined4 uStack_108;
  undefined4 uStack_104;
  undefined8 uStack_c8;
  undefined1 auStack_b8 [144];
  
  fVar27 = *(float *)(param_3 + 1);
  *(undefined8 *)param_2 = *param_3;
  param_2[2] = fVar27;
  iVar22 = 1;
  if (param_5 != '\0') {
    iVar22 = 4;
  }
  iVar11 = (**(code **)(*param_4 + 0x208))(param_4);
  fVar27 = *(float *)(*(longlong *)(param_1 + 0x4b98) + 0x4c);
  if (iVar11 != 1) {
    fVar27 = fVar27 / _DAT_182af97ac;
  }
  cVar9 = FUN_1807de770(param_1);
  if (cVar9 == '\0') {
    auStackX_8[0] = *(undefined4 *)(param_1 + 0x4990);
    lVar21 = 0x183c62cd0;
    if (*(char *)(*(longlong *)(param_1 + 0x18) + 0x348) != '\x02') {
      lVar21 = 0x183c62d20;
    }
    iVar11 = FUN_1807f8450(lVar21,auStackX_8);
    if ((-1 < iVar11) && (iVar11 < *(int *)(lVar21 + 0x28))) {
      uVar19 = *(uint *)(lVar21 + 0x2c) & 0x7fffffff;
      if (uVar19 == 0) {
        lVar14 = 0;
      }
      else {
        lVar14 = *(longlong *)(lVar21 + 0x30);
      }
      if (-2 < *(int *)(lVar14 + 8 + (longlong)iVar11 * 0xc)) {
        lVar14 = 0;
        if (uVar19 != 0) {
          lVar14 = *(longlong *)(lVar21 + 0x30);
        }
        if (*(char *)(lVar14 + 4 + (longlong)iVar11 * 0xc) != '\0') goto LAB_180803854;
      }
    }
    lVar21 = param_4[2];
    if (lVar21 == 0) {
      uVar19 = 0xffffffff;
    }
    else {
      uVar1 = *(uint *)(lVar21 + 0x10);
      uVar19 = 0x7fff;
      if (uVar1 != 0xffffffff) {
        uVar19 = uVar1 & 0x7fff;
      }
      uVar19 = ((uVar1 >> 0xf) - (*(uint *)(lVar21 + 0x30) & 1)) * 0x8000 | uVar19;
    }
    cVar9 = FUN_18081a070(param_1,uVar19);
    if (cVar9 == '\0') goto LAB_180803861;
  }
LAB_180803854:
  fVar27 = fVar27 * *(float *)(*(longlong *)(param_1 + 0x4b98) + 0x5c);
LAB_180803861:
  pfVar15 = (float *)FUN_180e1cb90(*(undefined8 *)(param_1 + 0x18));
  pcVar3 = *(code **)(*param_4 + 0x610);
  uVar16 = FUN_180b7b780(*(undefined8 *)(param_1 + 0x18),&fStack_358,0,0);
  pfVar17 = (float *)(*pcVar3)(param_4,&fStack_368,uVar16,1);
  fVar8 = _DAT_182b06bdc;
  fVar7 = _DAT_1829d740c;
  uVar6 = _DAT_1829d7388;
  fVar5 = _DAT_1829d7354;
  fVar23 = SQRT((pfVar15[1] - pfVar17[1]) * (pfVar15[1] - pfVar17[1]) +
                (*pfVar15 - *pfVar17) * (*pfVar15 - *pfVar17));
  pfVar15 = (float *)(*(longlong *)(param_1 + 0x4b98) + 0x54);
  if (*pfVar15 <= fVar23 && fVar23 != *pfVar15) {
    fVar27 = fVar27 * *(float *)(*(longlong *)(param_1 + 0x4b98) + 0x58);
  }
  iVar11 = 0;
  fVar23 = 0.0;
  fVar25 = fVar27;
  do {
    iVar12 = RandomInt(0,1);
    if (iVar12 == 0) {
      fVar26 = fVar7;
    }
    else {
      fVar26 = fVar5;
    }
    fVar24 = (float)RandomFloat(fVar23,fVar25);
    fVar2 = *(float *)(param_3 + 1);
    *(undefined8 *)param_2 = *param_3;
    param_2[2] = fVar2;
    param_2[1] = fVar24 * fVar26 + param_2[1];
    *param_2 = fVar24 * fVar26 + *param_2;
    fVar26 = fVar25;
    if (param_5 != '\0') {
      FUN_1825cfc40(param_2,&fStack_358,0,0);
      pfVar15 = (float *)FUN_180b7b780(*(undefined8 *)(param_1 + 0x18),auStack_1a8,0,0);
      fVar23 = (*(float *)g_flConfigMaxCoord_exref + *(float *)g_flConfigMaxCoord_exref) * fVar8;
      fStack_360 = fStack_350 * fVar23 + pfVar15[2];
      fStack_364 = fStack_354 * fVar23 + pfVar15[1];
      fStack_368 = fStack_358 * fVar23 + *pfVar15;
      func_0x00018024f370(auStack_148);
      uStack_128 = 0;
      uStack_120 = 0;
      uStack_118 = 0;
      uStack_104 = 0x7000000;
      uStack_110 = 0;
      uStack_10c = 0xffffffff;
      uStack_108 = 0;
      uStack_c8 = 0xffffffffffffffff;
      FUN_18260beb0(auStack_178);
      plVar4 = *(longlong **)(param_1 + 0x18);
      uStack_2e8 = 0;
      uStack_2e0 = 0;
      uStack_2c8 = 0;
      uStack_2d8 = 0xffffffffffffffff;
      bStack_2bf = bStack_2bf & 0xc9 | 0x49;
      uStack_2d0 = 0xffffffffffffffff;
      puStack_2f8 = &UNK_1829c9480;
      uStack_2c4 = 0xf00ffff;
      uStack_2b8 = 0;
      uStack_2c0 = 3;
      uStack_2f0 = 0x1c1003;
      uVar13 = func_0x000181c51f70(plVar4);
      uStack_2d8 = CONCAT44(uStack_2d8._4_4_,uVar13);
      uVar10 = FUN_181c5e4d0(plVar4);
      uStack_2c8 = CONCAT22(uStack_2c8._2_2_,uVar10);
      if ((plVar4 == (longlong *)0x0) ||
         ((lVar21 = (**(code **)(*plVar4 + 0x228))(plVar4), lVar21 != 0 &&
          (lVar21 = (**(code **)(*plVar4 + 0x228))(plVar4), (*(byte *)(lVar21 + 0x5a) & 4) != 0))))
      {
        uVar13 = 0xffffffff;
      }
      else {
        uVar19 = *(uint *)((longlong)plVar4 + 0x3ec);
        if ((uVar19 != 0xffffffff) && (_DAT_1839cbf50 != 0)) {
          if ((uVar19 == 0xfffffffe) ||
             ((lVar21 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar19 & 0x7fff) >> 9) * 8),
              lVar21 == 0 ||
              (puVar20 = (undefined8 *)((ulonglong)(uVar19 & 0x1ff) * 0x70 + lVar21),
              puVar20 == (undefined8 *)0x0)))) {
            puVar20 = (undefined8 *)0x0;
          }
          else if (*(uint *)(puVar20 + 2) != uVar19) {
            puVar20 = (undefined8 *)0x0;
          }
          if (puVar20 != (undefined8 *)0x0) {
            uVar13 = func_0x000181c51f70(*puVar20);
            goto LAB_180803b3b;
          }
        }
        uVar13 = func_0x000181c51f70(0);
      }
LAB_180803b3b:
      uStack_2d0 = CONCAT44(uStack_2d0._4_4_,uVar13);
      uVar16 = FUN_180b7b780(*(undefined8 *)(param_1 + 0x18),auStack_19c,0,0);
      auStack_2a8._8_4_ = _DAT_1829c8cb8;
      auStack_2a8._0_8_ = _DAT_1829c8cb0;
      auStack_2a8._12_4_ = 0;
      uStack_270 = 0;
      aauStack_298[0]._8_4_ = _DAT_1829c8cb8;
      aauStack_298[0]._0_8_ = _DAT_1829c8cb0;
      aauStack_298[0]._12_4_ = 0;
      FUN_181c86430(_DAT_183810010,aauStack_298,uVar16,&fStack_368,&puStack_2f8,auStack_178);
      func_0x00018024f370(auStack_238);
      uStack_1f4 = 0x7000000;
      uStack_218 = 0;
      uStack_210 = 0;
      uStack_208 = 0;
      uStack_200 = 0;
      uStack_1f8 = 0;
      uStack_1fc = 0xffffffff;
      uStack_1b8 = 0xffffffffffffffff;
      FUN_18260beb0();
      plVar4 = *(longlong **)(param_1 + 0x18);
      bStack_30f = bStack_30f & 0xc9 | 0x49;
      uStack_338 = 0;
      uStack_330 = 0;
      uStack_318 = 0;
      uStack_308 = 0;
      uStack_340 = 0;
      puStack_348 = &UNK_1829c9480;
      uStack_328 = 0xffffffffffffffff;
      uStack_320 = 0xffffffffffffffff;
      uStack_314 = 0xf00ffff;
      uStack_310 = 3;
      uVar13 = func_0x000181c51f70(plVar4);
      uStack_328 = CONCAT44(uStack_328._4_4_,uVar13);
      uVar10 = FUN_181c5e4d0(plVar4);
      uStack_318 = CONCAT22(uStack_318._2_2_,uVar10);
      if ((plVar4 == (longlong *)0x0) ||
         ((lVar21 = (**(code **)(*plVar4 + 0x228))(plVar4), lVar21 != 0 &&
          (lVar21 = (**(code **)(*plVar4 + 0x228))(plVar4), (*(byte *)(lVar21 + 0x5a) & 4) != 0))))
      {
        uVar13 = 0xffffffff;
      }
      else {
        uVar19 = *(uint *)((longlong)plVar4 + 0x3ec);
        if ((uVar19 != 0xffffffff) && (_DAT_1839cbf50 != 0)) {
          if ((uVar19 == 0xfffffffe) ||
             ((lVar21 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar19 & 0x7fff) >> 9) * 8),
              lVar21 == 0 ||
              (puVar20 = (undefined8 *)((ulonglong)(uVar19 & 0x1ff) * 0x70 + lVar21),
              puVar20 == (undefined8 *)0x0)))) {
            puVar20 = (undefined8 *)0x0;
          }
          else if (*(uint *)(puVar20 + 2) != uVar19) {
            puVar20 = (undefined8 *)0x0;
          }
          if (puVar20 != (undefined8 *)0x0) {
            uVar13 = func_0x000181c51f70(*puVar20);
            goto LAB_180803d09;
          }
        }
        uVar13 = func_0x000181c51f70(0);
      }
LAB_180803d09:
      uStack_320 = CONCAT44(uStack_320._4_4_,uVar13);
      lVar21 = FUN_180bc2760(*(undefined1 *)(*(longlong *)(param_1 + 0x18) + 0x348));
      uStack_338 = *(ulonglong *)(lVar21 + 0x18) | 0x30;
      uStack_340 = 0x1c1003;
      uStack_330 = 0x800000000;
      uVar16 = FUN_180b7b780(*(undefined8 *)(param_1 + 0x18),auStack_190,0,0);
      uVar18 = func_0x00018024fc10(auStack_b8,uVar6);
      func_0x00018024f830(aauStack_298,uVar18);
      FUN_181c86430(_DAT_183810010,aauStack_298,uVar16,&fStack_368,&puStack_348,auStack_268);
      if (plStack_260 != param_4) {
        return param_2;
      }
      fVar26 = fVar25 + fVar27 * *(float *)(*(longlong *)(param_1 + 0x4b98) + 0x50);
      fVar23 = fVar25;
    }
    iVar11 = iVar11 + 1;
    fVar25 = fVar26;
    if (iVar22 <= iVar11) {
      return param_2;
    }
  } while( true );
}

