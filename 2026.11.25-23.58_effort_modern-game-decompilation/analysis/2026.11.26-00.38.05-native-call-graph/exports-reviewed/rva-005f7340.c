
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

longlong * FUN_1805f7340(longlong *param_1,longlong *param_2,longlong *param_3)

{
  longlong lStackX_20;
  longlong alStack_18 [2];
  
  lStackX_20 = *param_3;
  (**(code **)(*param_1 + 0xc58))(param_1,alStack_18,&lStackX_20);
  if (alStack_18[0] == _DAT_183c325a0) {
    *param_2 = 0;
    alStack_18[0] = *param_3;
  }
  *param_2 = alStack_18[0];
  return param_2;
}

