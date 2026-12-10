
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

float * FUN_1807febc0(longlong param_1,float *param_2,longlong *param_3)

{
  uint *puVar1;
  bool bVar2;
  bool bVar3;
  bool bVar4;
  ulonglong uVar5;
  undefined4 uVar6;
  undefined4 uVar7;
  char cVar8;
  int iVar9;
  uint uVar10;
  undefined8 *puVar11;
  float *pfVar12;
  longlong *plVar13;
  longlong lVar14;
  undefined8 uVar15;
  longlong *plVar16;
  uint *puVar17;
  float fVar18;
  float fVar19;
  float fVar20;
  float fVar21;
  float fVar22;
  float fVar23;
  float fVar24;
  float fVar25;
  undefined8 uStack_118;
  float fStack_110;
  undefined8 uStack_108;
  float fStack_100;
  undefined1 auStack_f8 [16];
  int aiStack_e8 [2];
  uint *puStack_e0;
  undefined8 uStack_d8;
  
  puVar11 = (undefined8 *)FUN_180e1cb90(param_3);
  uStack_108 = *puVar11;
  fVar18 = (float)uStack_108;
  fVar19 = (float)((ulonglong)uStack_108 >> 0x20);
  fVar24 = *(float *)(puVar11 + 1);
  fStack_100 = fVar24;
  if (*(char *)(*(longlong *)(param_1 + 0x4b98) + 0xa0) != '\0') {
    iVar9 = (**(code **)(*param_3 + 0x208))(param_3);
    uVar6 = _DAT_182b5a17c;
    if (iVar9 == 8) {
      fVar18 = (float)RandomFloat(_DAT_182b5a17c);
      fVar19 = (float)RandomFloat(uVar6);
      RandomFloat(uVar6);
      fVar18 = (float)uStack_108 + fVar18;
      fVar19 = uStack_108._4_4_ + fVar19;
      fVar24 = fStack_100 + 0.0;
      fVar23 = fVar18;
      fVar25 = fVar19;
      goto LAB_1807fecd9;
    }
  }
  fVar23 = (float)uStack_108;
  fVar25 = uStack_108._4_4_;
LAB_1807fecd9:
  iVar9 = (**(code **)(*param_3 + 0x208))(param_3);
  if (iVar9 == 0x1c) {
    FUN_1804a33b0(&uStack_108);
    param_2[2] = fVar24 + 0.0;
    *param_2 = fVar23 + (float)uStack_108;
    param_2[1] = uStack_108._4_4_ + fVar25;
  }
  else {
    iVar9 = (**(code **)(*param_3 + 0x208))(param_3);
    uVar7 = _DAT_182b5a180;
    uVar6 = _DAT_1829d740c;
    if (iVar9 == 0x1f) {
      fVar18 = (float)RandomFloat(_DAT_182b5a180);
      fVar19 = (float)RandomFloat(uVar7);
      RandomFloat(uVar7);
      *param_2 = fVar23 + fVar18;
      param_2[1] = fVar25 + fVar19;
      param_2[2] = fVar24 + 0.0;
    }
    else {
      puStack_e0 = (uint *)0x0;
      uStack_d8 = 0;
      aiStack_e8[0] = 0;
      uStack_108 = CONCAT44(fVar19,fVar18);
      fStack_100 = fVar24;
      FUN_1807e2660(param_1,aiStack_e8,&uStack_108,_DAT_1829d740c,_DAT_1829d740c);
      pfVar12 = (float *)FUN_180e1cb90(*(undefined8 *)(param_1 + 0x18));
      fVar21 = fVar25 - pfVar12[1];
      fVar22 = fVar24 - pfVar12[2];
      fVar19 = fVar23 - *pfVar12;
      uStack_118 = CONCAT44(fVar21,fVar19);
      fVar18 = fVar21 * fVar21 + fVar22 * fVar22 + fVar19 * fVar19;
      fStack_110 = fVar22;
      if (fVar18 < 0.0) {
        fVar18 = (float)FUN_1828dc018(fVar18);
      }
      else {
        fVar18 = SQRT(fVar18);
      }
      if ((fVar18 < _DAT_1829d72ec) || (_DAT_1829d73f0 < fVar18)) {
        if (fVar18 == 0.0) {
          uStack_118 = 0;
          fStack_110 = 0.0;
        }
        else {
          FUN_1825d1130(&uStack_118);
        }
      }
      else {
        fVar18 = _DAT_1829d7354 / fVar18;
        fStack_110 = fVar18 * fVar22;
        uStack_118 = CONCAT44(fVar18 * fVar21,fVar18 * fVar19);
      }
      cVar8 = FUN_1807de770(param_1);
      bVar4 = false;
      bVar3 = false;
      puVar1 = puStack_e0 + (longlong)aiStack_e8[0] * 3;
      for (puVar17 = puStack_e0; puVar17 != puVar1; puVar17 = puVar17 + 3) {
        plVar16 = (longlong *)0x0;
        uVar10 = *puVar17;
        if ((uVar10 == 0xffffffff) || (_DAT_1839cbf50 == 0)) {
LAB_1807fef6e:
          plVar13 = plVar16;
        }
        else {
          if ((uVar10 == 0xfffffffe) ||
             ((lVar14 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar10 & 0x7fff) >> 9) * 8),
              lVar14 == 0 ||
              (plVar13 = (longlong *)((ulonglong)(uVar10 & 0x1ff) * 0x70 + lVar14),
              plVar13 == (longlong *)0x0)))) {
            plVar13 = plVar16;
          }
          else if (*(uint *)(plVar13 + 2) != uVar10) {
            plVar13 = plVar16;
          }
          if (plVar13 == (longlong *)0x0) goto LAB_1807fef6e;
          plVar13 = (longlong *)*plVar13;
        }
        iVar9 = (**(code **)(*plVar13 + 0x208))();
        if (iVar9 == 5) {
LAB_1807fefe8:
          bVar2 = true;
        }
        else {
          uVar10 = *puVar17;
          if ((uVar10 == 0xffffffff) || (_DAT_1839cbf50 == 0)) {
LAB_1807fefd2:
            plVar13 = plVar16;
          }
          else {
            if ((uVar10 == 0xfffffffe) ||
               ((lVar14 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar10 & 0x7fff) >> 9) * 8),
                lVar14 == 0 ||
                (plVar13 = (longlong *)((ulonglong)(uVar10 & 0x1ff) * 0x70 + lVar14),
                plVar13 == (longlong *)0x0)))) {
              plVar13 = plVar16;
            }
            else if (*(uint *)(plVar13 + 2) != uVar10) {
              plVar13 = plVar16;
            }
            if (plVar13 == (longlong *)0x0) goto LAB_1807fefd2;
            plVar13 = (longlong *)*plVar13;
          }
          iVar9 = (**(code **)(*plVar13 + 0x208))();
          if (iVar9 == 0x1d) goto LAB_1807fefe8;
          bVar2 = false;
        }
        uVar10 = *puVar17;
        if ((uVar10 == 0xffffffff) || (_DAT_1839cbf50 == 0)) {
LAB_1807ff040:
          plVar13 = plVar16;
        }
        else {
          if ((uVar10 == 0xfffffffe) ||
             ((lVar14 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar10 & 0x7fff) >> 9) * 8),
              lVar14 == 0 ||
              (plVar13 = (longlong *)((ulonglong)(uVar10 & 0x1ff) * 0x70 + lVar14),
              plVar13 == (longlong *)0x0)))) {
            plVar13 = plVar16;
          }
          else if (*(uint *)(plVar13 + 2) != uVar10) {
            plVar13 = plVar16;
          }
          if (plVar13 == (longlong *)0x0) goto LAB_1807ff040;
          plVar13 = (longlong *)*plVar13;
        }
        if (bVar2) {
          if ((char)plVar13[0x69] != *(char *)(*(longlong *)(param_1 + 0x18) + 0x348)) {
            if ((uVar10 != 0xffffffff) && (_DAT_1839cbf50 != 0)) {
              if ((uVar10 == 0xfffffffe) ||
                 ((lVar14 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar10 & 0x7fff) >> 9) * 8),
                  lVar14 == 0 ||
                  (plVar13 = (longlong *)((ulonglong)(uVar10 & 0x1ff) * 0x70 + lVar14),
                  plVar13 == (longlong *)0x0)))) {
                plVar13 = plVar16;
              }
              else if (*(uint *)(plVar13 + 2) != uVar10) {
                plVar13 = plVar16;
              }
              if (plVar13 != (longlong *)0x0) {
                plVar16 = (longlong *)*plVar13;
              }
            }
            puVar11 = (undefined8 *)FUN_180e1cb90(*(longlong *)(param_1 + 0x18));
            lVar14 = (**(code **)(*plVar16 + 0x228))(plVar16);
            if (lVar14 == 0) {
              pfVar12 = (float *)FUN_180e1cb90();
              uStack_108 = *puVar11;
              fVar20 = *pfVar12 - (float)uStack_108;
              fVar18 = pfVar12[1] - (float)((ulonglong)uStack_108 >> 0x20);
              fVar18 = (pfVar12[2] - *(float *)(puVar11 + 1)) *
                       (pfVar12[2] - *(float *)(puVar11 + 1)) + fVar18 * fVar18 + fVar20 * fVar20;
              if (fVar18 < 0.0) {
                fVar18 = (float)FUN_1828dc018(fVar18);
              }
              else {
                fVar18 = SQRT(fVar18);
              }
            }
            else {
              uVar15 = (**(code **)(*plVar16 + 0x228))(plVar16);
              fVar18 = (float)FUN_181d979a0(uVar15,puVar11);
            }
            uVar10 = *puVar17;
            if ((uVar10 == 0xffffffff) || (_DAT_1839cbf50 == 0)) {
LAB_1807ff1a5:
              uVar15 = 0;
            }
            else {
              if ((uVar10 == 0xfffffffe) ||
                 ((lVar14 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar10 & 0x7fff) >> 9) * 8),
                  lVar14 == 0 ||
                  (puVar11 = (undefined8 *)((ulonglong)(uVar10 & 0x1ff) * 0x70 + lVar14),
                  puVar11 == (undefined8 *)0x0)))) {
                puVar11 = (undefined8 *)0x0;
              }
              else if (*(uint *)(puVar11 + 2) != uVar10) {
                puVar11 = (undefined8 *)0x0;
              }
              if (puVar11 == (undefined8 *)0x0) goto LAB_1807ff1a5;
              uVar15 = *puVar11;
            }
            fVar20 = (float)FUN_180804200(param_1,uVar15);
            bVar3 = bVar4;
            if (fVar18 < fVar20 * *(float *)(*(longlong *)(param_1 + 0x4b98) + 0x38)) {
              bVar3 = true;
              bVar4 = true;
            }
          }
        }
      }
      if (((cVar8 != '\0') || (bVar3)) || (cVar8 = FUN_180c4aca0(param_3), cVar8 != '\0')) {
        FUN_1808011b0(param_1,param_2);
      }
      else {
        uVar15 = FUN_180542580(*(longlong *)(param_1 + 0x18) + 0x10e0,0x15);
        lVar14 = FUN_1828cef50(uVar15,0,0x1838be2a0,0x18391b420,0);
        fVar18 = fStack_110;
        uVar15 = uStack_118;
        if (lVar14 == 0) {
          pfVar12 = (float *)FUN_180e1cb90(*(undefined8 *)(param_1 + 0x18));
          fVar23 = fVar19 * _DAT_1829d7350 + *pfVar12;
          fVar25 = fVar21 * _DAT_1829d7350 + pfVar12[1];
          fVar24 = fVar22 * _DAT_1829d7350 + pfVar12[2];
        }
        else {
          fVar21 = (float)uStack_118;
          uVar5 = (ulonglong)uStack_118 >> 0x20;
          fVar19 = (float)FUN_18026d1b0(lVar14);
          uStack_108 = uVar15;
          fVar23 = fVar23 - fVar21 * fVar19;
          fVar25 = fVar25 - (float)uVar5 * fVar19;
          fVar24 = fVar24 - fVar18 * fVar19;
        }
        fVar18 = (float)RandomFloat(CONCAT44(_UNK_1829d74a4,
                                             *(uint *)(*(longlong *)(param_1 + 0x4b98) + 0x30) ^
                                             _DAT_1829d74a0));
        fStack_100 = ((float)uStack_118 * 0.0 - uStack_118._4_4_ * 0.0) * fVar18 + fVar24;
        uStack_108 = CONCAT44((fStack_110 * 0.0 - (float)uStack_118) * fVar18 + fVar25,
                              (uStack_118._4_4_ - fStack_110 * 0.0) * fVar18 + fVar23);
        puVar11 = (undefined8 *)FUN_1807fa390(param_1,auStack_f8,&uStack_108,aiStack_e8,uVar6,uVar6)
        ;
        fVar24 = *(float *)(puVar11 + 1);
        *(undefined8 *)param_2 = *puVar11;
        param_2[2] = fVar24;
      }
      aiStack_e8[0] = 0;
      if ((uStack_d8 & 0xc000000000000000) == 0) {
        uVar10 = uStack_d8._4_4_;
        if (puStack_e0 != (uint *)0x0) {
          (**(code **)(**(longlong **)g_pMemAlloc_exref + 0x18))();
          puStack_e0 = (uint *)0x0;
          uVar10 = uStack_d8._4_4_;
        }
        uStack_d8 = uStack_d8 & 0xffffffff00000000;
        if (((uVar10 & 0xc0000000) == 0) && (puStack_e0 != (uint *)0x0)) {
          (**(code **)(**(longlong **)g_pMemAlloc_exref + 0x18))();
        }
      }
    }
  }
  return param_2;
}

