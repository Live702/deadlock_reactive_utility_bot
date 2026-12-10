
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_1807ffdb0(longlong param_1,longlong param_2)

{
  undefined8 *puVar1;
  uint uVar2;
  code *pcVar3;
  code *pcVar4;
  longlong lVar5;
  uint uVar6;
  longlong unaff_GS_OFFSET;
  float fVar7;
  undefined8 uStackX_8;
  undefined8 uStackX_10;
  
  if (*(float *)(param_1 + 0x1710) <= 0.0 && *(float *)(param_1 + 0x1710) != 0.0) {
    lVar5 = FUN_18026e850(*(undefined8 *)(param_1 + 0x1868));
    if (lVar5 != 0) {
      puVar1 = (undefined8 *)(lVar5 + 0x4c8);
      pcVar3 = *(code **)*puVar1;
      lVar5 = *(longlong *)(*(longlong *)(unaff_GS_OFFSET + 0x58) + (ulonglong)__tls_index * 8);
      if (*(int *)(lVar5 + 0x4b48) < _DAT_1839cbf80) {
        FUN_1828cd2bc(&DAT_1839cbf80);
        if (_DAT_1839cbf80 == -1) {
          _DAT_1839cbf78 = _MakeGlobalSymbol(&UNK_1829ca250);
          FUN_1828cd250(&DAT_1839cbf80);
        }
      }
      uStackX_10 = _DAT_1839cbf78;
      pcVar4 = *(code **)*puVar1;
      if (*(int *)(lVar5 + 0x4b48) < _DAT_1839cbf80) {
        FUN_1828cd2bc(&DAT_1839cbf80);
        if (_DAT_1839cbf80 == -1) {
          _DAT_1839cbf78 = _MakeGlobalSymbol(&UNK_1829ca250);
          FUN_1828cd250(&DAT_1839cbf80);
        }
      }
      uStackX_8 = _DAT_1839cbf78;
      lVar5 = (*pcVar4)(puVar1,&uStackX_8);
      fVar7 = *(float *)(lVar5 + 0x5c);
      lVar5 = (*pcVar3)(puVar1,&uStackX_10);
      *(float *)(param_1 + 0x1710) = (fVar7 + *(float *)(lVar5 + 0x58)) * _DAT_1829d7330;
    }
  }
  if ((param_2 == 0) || (lVar5 = *(longlong *)(param_2 + 0x10), lVar5 == 0)) {
    uVar6 = 0xffffffff;
  }
  else {
    uVar2 = *(uint *)(lVar5 + 0x10);
    uVar6 = 0x7fff;
    if (uVar2 != 0xffffffff) {
      uVar6 = uVar2 & 0x7fff;
    }
    uVar6 = ((uVar2 >> 0xf) - (*(uint *)(lVar5 + 0x30) & 1)) * 0x8000 | uVar6;
  }
  fVar7 = FUN_1807ff430(*(undefined **)(param_1 + 0x1870),uVar6);
  return (int)fVar7;
}

