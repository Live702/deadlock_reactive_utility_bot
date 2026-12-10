
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180c39910 <.text+0xc38910>:
   180c39910:	48 8b c4             	mov    rax,rsp
   180c39913:	44 88 48 20          	mov    BYTE PTR [rax+0x20],r9b
   180c39917:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
   180c3991b:	55                   	push   rbp
   180c3991c:	53                   	push   rbx
   180c3991d:	56                   	push   rsi
   180c3991e:	57                   	push   rdi
   180c3991f:	41 56                	push   r14
   180c39921:	48 8d 68 a8          	lea    rbp,[rax-0x58]
   180c39925:	48 81 ec 30 01 00 00 	sub    rsp,0x130
   180c3992c:	0f 29 70 c8          	movaps XMMWORD PTR [rax-0x38],xmm6
   180c39930:	48 8b f9             	mov    rdi,rcx
   180c39933:	0f 29 78 b8          	movaps XMMWORD PTR [rax-0x48],xmm7
   180c39937:	48 8b ca             	mov    rcx,rdx
   180c3993a:	44 0f 29 40 a8       	movaps XMMWORD PTR [rax-0x58],xmm8
   180c3993f:	44 0f 29 48 98       	movaps XMMWORD PTR [rax-0x68],xmm9
   180c39944:	44 0f 29 50 88       	movaps XMMWORD PTR [rax-0x78],xmm10
   180c39949:	44 0f 29 98 78 ff ff 	movaps XMMWORD PTR [rax-0x88],xmm11
   180c39950:	ff 
   180c39951:	44 0f 29 a0 68 ff ff 	movaps XMMWORD PTR [rax-0x98],xmm12
   180c39958:	ff 
   180c39959:	44 0f 29 a8 58 ff ff 	movaps XMMWORD PTR [rax-0xa8],xmm13
   180c39960:	ff 
   180c39961:	44 0f 29 b0 48 ff ff 	movaps XMMWORD PTR [rax-0xb8],xmm14
   180c39968:	ff 
   180c39969:	44 0f 28 f2          	movaps xmm14,xmm2
   180c3996d:	48 8d 45 68          	lea    rax,[rbp+0x68]
   180c39971:	c7 45 70 00 ff ff ff 	mov    DWORD PTR [rbp+0x70],0xffffff00
   180c39978:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
   180c3997c:	48 8d 45 78          	lea    rax,[rbp+0x78]
   180c39980:	48 89 45 88          	mov    QWORD PTR [rbp-0x78],rax
   180c39984:	48 8d 45 70          	lea    rax,[rbp+0x70]
   180c39988:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
   180c3998c:	48 8d 45 60          	lea    rax,[rbp+0x60]
   180c39990:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
   180c39994:	c7 45 60 ff 00 00 ff 	mov    DWORD PTR [rbp+0x60],0xff0000ff
   180c3999b:	e8 f0 31 1e 00       	call   0x180e1cb90
   180c399a0:	48 8b 5d 68          	mov    rbx,QWORD PTR [rbp+0x68]
   180c399a4:	4c 8b f0             	mov    r14,rax
   180c399a7:	48 8b cb             	mov    rcx,rbx
   180c399aa:	48 8b 13             	mov    rdx,QWORD PTR [rbx]
   180c399ad:	ff 92 28 02 00 00    	call   QWORD PTR [rdx+0x228]
   180c399b3:	48 8d 35 f6 f2 d8 01 	lea    rsi,[rip+0x1d8f2f6]        # 0x1829c8cb0
   180c399ba:	48 85 c0             	test   rax,rax
   180c399bd:	75 05                	jne    0x180c399c4
   180c399bf:	48 8b c6             	mov    rax,rsi
   180c399c2:	eb 14                	jmp    0x180c399d8
   180c399c4:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   180c399c7:	48 8b cb             	mov    rcx,rbx
   180c399ca:	ff 90 28 02 00 00    	call   QWORD PTR [rax+0x228]
   180c399d0:	48 8b c8             	mov    rcx,rax
   180c399d3:	e8 c8 78 17 01       	call   0x181db12a0
   180c399d8:	f3 0f 10 50 08       	movss  xmm2,DWORD PTR [rax+0x8]
   180c399dd:	45 0f 57 c0          	xorps  xmm8,xmm8
   180c399e1:	48 8b 5d 68          	mov    rbx,QWORD PTR [rbp+0x68]
   180c399e5:	0f 28 ca             	movaps xmm1,xmm2
   180c399e8:	f3 41 0f 59 c8       	mulss  xmm1,xmm8
   180c399ed:	f3 41 0f 58 56 08    	addss  xmm2,DWORD PTR [r14+0x8]
   180c399f3:	0f 28 c1             	movaps xmm0,xmm1
   180c399f6:	f3 41 0f 58 46 04    	addss  xmm0,DWORD PTR [r14+0x4]
   180c399fc:	f3 41 0f 58 0e       	addss  xmm1,DWORD PTR [r14]
   180c39a01:	f3 0f 11 54 24 38    	movss  DWORD PTR [rsp+0x38],xmm2
   180c39a07:	f3 0f 11 44 24 34    	movss  DWORD PTR [rsp+0x34],xmm0
   180c39a0d:	f3 0f 11 4c 24 30    	movss  DWORD PTR [rsp+0x30],xmm1
   180c39a13:	48 85 db             	test   rbx,rbx
   180c39a16:	74 56                	je     0x180c39a6e
   180c39a18:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   180c39a1b:	48 8b cb             	mov    rcx,rbx
   180c39a1e:	ff 90 38 05 00 00    	call   QWORD PTR [rax+0x538]
   180c39a24:	84 c0                	test   al,al
   180c39a26:	74 42                	je     0x180c39a6a
   180c39a28:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   180c39a2b:	48 8b cb             	mov    rcx,rbx
   180c39a2e:	ff 90 d8 0c 00 00    	call   QWORD PTR [rax+0xcd8]
   180c39a34:	84 c0                	test   al,al
   180c39a36:	75 32                	jne    0x180c39a6a
   180c39a38:	48 8b cb             	mov    rcx,rbx
   180c39a3b:	e8 c0 ec f3 ff       	call   0x180b78700
   180c39a40:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   180c39a43:	48 8d 54 24 70       	lea    rdx,[rsp+0x70]
   180c39a48:	48 8b cb             	mov    rcx,rbx
   180c39a4b:	0f 28 f8             	movaps xmm7,xmm0
   180c39a4e:	ff 90 c8 05 00 00    	call   QWORD PTR [rax+0x5c8]
   180c39a54:	f2 0f 10 08          	movsd  xmm1,QWORD PTR [rax]
   180c39a58:	f2 0f 11 4c 24 30    	movsd  QWORD PTR [rsp+0x30],xmm1
   180c39a5e:	8b 58 08             	mov    ebx,DWORD PTR [rax+0x8]
   180c39a61:	89 5c 24 38          	mov    DWORD PTR [rsp+0x38],ebx
   180c39a65:	e9 a2 00 00 00       	jmp    0x180c39b0c
   180c39a6a:	48 8b 5d 68          	mov    rbx,QWORD PTR [rbp+0x68]
   180c39a6e:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   180c39a71:	48 8b cb             	mov    rcx,rbx
   180c39a74:	ff 90 28 02 00 00    	call   QWORD PTR [rax+0x228]
   180c39a7a:	48 85 c0             	test   rax,rax
   180c39a7d:	75 05                	jne    0x180c39a84
   180c39a7f:	48 8b c6             	mov    rax,rsi
   180c39a82:	eb 14                	jmp    0x180c39a98
   180c39a84:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   180c39a87:	48 8b cb             	mov    rcx,rbx
   180c39a8a:	ff 90 28 02 00 00    	call   QWORD PTR [rax+0x228]
   180c39a90:	48 8b c8             	mov    rcx,rax
   180c39a93:	e8 18 78 17 01       	call   0x181db12b0
   180c39a98:	f2 0f 10 00          	movsd  xmm0,QWORD PTR [rax]
   180c39a9c:	48 8b 5d 68          	mov    rbx,QWORD PTR [rbp+0x68]
   180c39aa0:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
   180c39aa3:	48 8b cb             	mov    rcx,rbx
   180c39aa6:	89 44 24 68          	mov    DWORD PTR [rsp+0x68],eax
   180c39aaa:	f2 0f 11 44 24 60    	movsd  QWORD PTR [rsp+0x60],xmm0
   180c39ab0:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   180c39ab3:	ff 90 28 02 00 00    	call   QWORD PTR [rax+0x228]
   180c39ab9:	48 85 c0             	test   rax,rax
   180c39abc:	74 17                	je     0x180c39ad5
   180c39abe:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   180c39ac1:	48 8b cb             	mov    rcx,rbx
   180c39ac4:	ff 90 28 02 00 00    	call   QWORD PTR [rax+0x228]
   180c39aca:	48 8b c8             	mov    rcx,rax
   180c39acd:	e8 ce 77 17 01       	call   0x181db12a0
   180c39ad2:	48 8b f0             	mov    rsi,rax
   180c39ad5:	f2 0f 10 0e          	movsd  xmm1,QWORD PTR [rsi]
   180c39ad9:	8b 46 08             	mov    eax,DWORD PTR [rsi+0x8]
   180c39adc:	0f 28 c1             	movaps xmm0,xmm1
   180c39adf:	8b 5c 24 38          	mov    ebx,DWORD PTR [rsp+0x38]
   180c39ae3:	0f 28 f9             	movaps xmm7,xmm1
   180c39ae6:	f3 0f 5c 7c 24 60    	subss  xmm7,DWORD PTR [rsp+0x60]
   180c39aec:	0f c6 c0 55          	shufps xmm0,xmm0,0x55
   180c39af0:	f3 0f 5c 44 24 64    	subss  xmm0,DWORD PTR [rsp+0x64]
   180c39af6:	89 44 24 78          	mov    DWORD PTR [rsp+0x78],eax
   180c39afa:	f2 0f 11 4c 24 70    	movsd  QWORD PTR [rsp+0x70],xmm1
   180c39b00:	f3 0f 5f f8          	maxss  xmm7,xmm0
   180c39b04:	f3 0f 59 3d 24 d8 d9 	mulss  xmm7,DWORD PTR [rip+0x1d9d824]        # 0x1829d7330
   180c39b0b:	01 
   180c39b0c:	f3 44 0f 10 54 24 34 	movss  xmm10,DWORD PTR [rsp+0x34]
   180c39b13:	0f 28 c7             	movaps xmm0,xmm7
   180c39b16:	f3 44 0f 10 4c 24 30 	movss  xmm9,DWORD PTR [rsp+0x30]
   180c39b1d:	45 0f 28 e2          	movaps xmm12,xmm10
   180c39b21:	f3 44 0f 5c 57 04    	subss  xmm10,DWORD PTR [rdi+0x4]
   180c39b27:	f3 41 0f 59 c0       	mulss  xmm0,xmm8
   180c39b2c:	45 0f 28 d9          	movaps xmm11,xmm9
   180c39b30:	f3 44 0f 5c 0f       	subss  xmm9,DWORD PTR [rdi]
   180c39b35:	66 44 0f 6e eb       	movd   xmm13,ebx
   180c39b3a:	0f 57 f6             	xorps  xmm6,xmm6
   180c39b3d:	f3 44 0f 5c d8       	subss  xmm11,xmm0
   180c39b42:	f3 44 0f 11 54 24 24 	movss  DWORD PTR [rsp+0x24],xmm10
   180c39b49:	f3 44 0f 5c e0       	subss  xmm12,xmm0
   180c39b4e:	f3 0f 11 74 24 28    	movss  DWORD PTR [rsp+0x28],xmm6
   180c39b54:	41 0f 28 ca          	movaps xmm1,xmm10
   180c39b58:	f3 44 0f 5c ef       	subss  xmm13,xmm7
   180c39b5d:	f3 41 0f 59 ca       	mulss  xmm1,xmm10
   180c39b62:	41 0f 28 c1          	movaps xmm0,xmm9
   180c39b66:	f3 41 0f 59 c1       	mulss  xmm0,xmm9
   180c39b6b:	f3 41 0f 58 c8       	addss  xmm1,xmm8
   180c39b70:	f3 44 0f 11 4c 24 20 	movss  DWORD PTR [rsp+0x20],xmm9
   180c39b77:	f3 0f 58 c8          	addss  xmm1,xmm0
   180c39b7b:	0f 57 c0             	xorps  xmm0,xmm0
   180c39b7e:	0f 2e c1             	ucomiss xmm0,xmm1
   180c39b81:	77 09                	ja     0x180c39b8c
   180c39b83:	0f 57 c0             	xorps  xmm0,xmm0
   180c39b86:	f3 0f 51 c1          	sqrtss xmm0,xmm1
   180c39b8a:	eb 08                	jmp    0x180c39b94
   180c39b8c:	0f 28 c1             	movaps xmm0,xmm1
   180c39b8f:	e8 84 24 ca 01       	call   0x1828dc018
   180c39b94:	f3 0f 10 0d 50 d7 d9 	movss  xmm1,DWORD PTR [rip+0x1d9d750]        # 0x1829d72ec
   180c39b9b:	01 
   180c39b9c:	0f 2f c8             	comiss xmm1,xmm0
   180c39b9f:	77 3e                	ja     0x180c39bdf
   180c39ba1:	0f 2f 05 48 d8 d9 01 	comiss xmm0,DWORD PTR [rip+0x1d9d848]        # 0x1829d73f0
   180c39ba8:	77 35                	ja     0x180c39bdf
   180c39baa:	f3 0f 10 35 a2 d7 d9 	movss  xmm6,DWORD PTR [rip+0x1d9d7a2]        # 0x1829d7354
   180c39bb1:	01 
   180c39bb2:	f3 0f 5e f0          	divss  xmm6,xmm0
   180c39bb6:	0f 28 de             	movaps xmm3,xmm6
   180c39bb9:	0f 28 ce             	movaps xmm1,xmm6
   180c39bbc:	f3 41 0f 59 d9       	mulss  xmm3,xmm9
   180c39bc1:	f3 41 0f 59 ca       	mulss  xmm1,xmm10
   180c39bc6:	f3 41 0f 59 f0       	mulss  xmm6,xmm8
   180c39bcb:	f3 0f 11 5c 24 20    	movss  DWORD PTR [rsp+0x20],xmm3
   180c39bd1:	f3 0f 11 4c 24 24    	movss  DWORD PTR [rsp+0x24],xmm1
   180c39bd7:	f3 0f 11 74 24 28    	movss  DWORD PTR [rsp+0x28],xmm6
   180c39bdd:	eb 3c                	jmp    0x180c39c1b
   180c39bdf:	41 0f 2e c0          	ucomiss xmm0,xmm8
   180c39be3:	7a 16                	jp     0x180c39bfb
   180c39be5:	75 14                	jne    0x180c39bfb
   180c39be7:	0f 57 db             	xorps  xmm3,xmm3
   180c39bea:	0f 57 c9             	xorps  xmm1,xmm1
   180c39bed:	f3 0f 11 5c 24 20    	movss  DWORD PTR [rsp+0x20],xmm3
   180c39bf3:	f3 0f 11 4c 24 24    	movss  DWORD PTR [rsp+0x24],xmm1
   180c39bf9:	eb 20                	jmp    0x180c39c1b
   180c39bfb:	48 8d 4c 24 20       	lea    rcx,[rsp+0x20]
   180c39c00:	e8 2b 75 99 01       	call   0x1825d1130
   180c39c05:	f3 0f 10 4c 24 24    	movss  xmm1,DWORD PTR [rsp+0x24]
   180c39c0b:	f3 0f 10 5c 24 20    	movss  xmm3,DWORD PTR [rsp+0x20]
   180c39c11:	8b 5c 24 38          	mov    ebx,DWORD PTR [rsp+0x38]
   180c39c15:	f3 0f 10 74 24 28    	movss  xmm6,DWORD PTR [rsp+0x28]
   180c39c1b:	48 8b 05 c6 4e 11 03 	mov    rax,QWORD PTR [rip+0x3114ec6]        # 0x183d4eae8
   180c39c22:	0f 28 c6             	movaps xmm0,xmm6
   180c39c25:	f3 41 0f 59 c0       	mulss  xmm0,xmm8
   180c39c2a:	0f 28 d1             	movaps xmm2,xmm1
   180c39c2d:	f3 41 0f 59 f0       	mulss  xmm6,xmm8
   180c39c32:	f3 0f 5c d0          	subss  xmm2,xmm0
   180c39c36:	f3 41 0f 59 c8       	mulss  xmm1,xmm8
   180c39c3b:	f3 0f 5c f3          	subss  xmm6,xmm3
   180c39c3f:	f3 41 0f 59 d8       	mulss  xmm3,xmm8
   180c39c44:	0f 28 c2             	movaps xmm0,xmm2
   180c39c47:	f3 0f 5c d9          	subss  xmm3,xmm1
   180c39c4b:	f3 0f 59 c7          	mulss  xmm0,xmm7
   180c39c4f:	0f 28 ce             	movaps xmm1,xmm6
   180c39c52:	f3 0f 59 cf          	mulss  xmm1,xmm7
   180c39c56:	f3 41 0f 59 c6       	mulss  xmm0,xmm14
   180c39c5b:	f3 41 0f 59 ce       	mulss  xmm1,xmm14
   180c39c60:	f3 41 0f 58 c3       	addss  xmm0,xmm11
   180c39c65:	f3 41 0f 58 cc       	addss  xmm1,xmm12
   180c39c6a:	f3 0f 11 44 24 50    	movss  DWORD PTR [rsp+0x50],xmm0
   180c39c70:	0f 28 c3             	movaps xmm0,xmm3
   180c39c73:	f3 0f 59 c7          	mulss  xmm0,xmm7
   180c39c77:	f3 0f 11 4c 24 54    	movss  DWORD PTR [rsp+0x54],xmm1
   180c39c7d:	f3 0f 10 0d 1b d8 d9 	movss  xmm1,DWORD PTR [rip+0x1d9d81b]        # 0x1829d74a0
   180c39c84:	01 
   180c39c85:	0f 57 d1             	xorps  xmm2,xmm1
   180c39c88:	f3 41 0f 59 c6       	mulss  xmm0,xmm14
   180c39c8d:	0f 57 f1             	xorps  xmm6,xmm1
   180c39c90:	f3 0f 59 d7          	mulss  xmm2,xmm7
   180c39c94:	0f 57 d9             	xorps  xmm3,xmm1
   180c39c97:	f3 0f 59 f7          	mulss  xmm6,xmm7
   180c39c9b:	f3 0f 59 df          	mulss  xmm3,xmm7
   180c39c9f:	f3 41 0f 58 c5       	addss  xmm0,xmm13
   180c39ca4:	f3 41 0f 59 d6       	mulss  xmm2,xmm14
   180c39ca9:	f3 41 0f 59 f6       	mulss  xmm6,xmm14
   180c39cae:	f3 41 0f 59 de       	mulss  xmm3,xmm14
   180c39cb3:	f3 41 0f 58 d3       	addss  xmm2,xmm11
   180c39cb8:	f3 41 0f 58 f4       	addss  xmm6,xmm12
   180c39cbd:	f3 0f 11 44 24 58    	movss  DWORD PTR [rsp+0x58],xmm0
   180c39cc3:	f3 41 0f 58 dd       	addss  xmm3,xmm13
   180c39cc8:	f3 0f 11 54 24 40    	movss  DWORD PTR [rsp+0x40],xmm2
   180c39cce:	f3 0f 11 74 24 44    	movss  DWORD PTR [rsp+0x44],xmm6
   180c39cd4:	f3 0f 11 5c 24 48    	movss  DWORD PTR [rsp+0x48],xmm3
   180c39cda:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   180c39cde:	0f 84 a4 00 00 00    	je     0x180c39d88
   180c39ce4:	f2 0f 10 44 24 30    	movsd  xmm0,QWORD PTR [rsp+0x30]
   180c39cea:	4c 8d 44 24 60       	lea    r8,[rsp+0x60]
   180c39cef:	8b 47 08             	mov    eax,DWORD PTR [rdi+0x8]
   180c39cf2:	48 8d 54 24 70       	lea    rdx,[rsp+0x70]
   180c39cf7:	f2 0f 11 44 24 60    	movsd  QWORD PTR [rsp+0x60],xmm0
   180c39cfd:	48 8d 4d 80          	lea    rcx,[rbp-0x80]
   180c39d01:	f2 0f 10 07          	movsd  xmm0,QWORD PTR [rdi]
   180c39d05:	f2 0f 11 44 24 70    	movsd  QWORD PTR [rsp+0x70],xmm0
   180c39d0b:	89 5c 24 68          	mov    DWORD PTR [rsp+0x68],ebx
   180c39d0f:	89 44 24 78          	mov    DWORD PTR [rsp+0x78],eax
   180c39d13:	e8 88 39 fd ff       	call   0x180c0d6a0
   180c39d18:	f2 0f 10 44 24 40    	movsd  xmm0,QWORD PTR [rsp+0x40]
   180c39d1e:	4c 8d 44 24 70       	lea    r8,[rsp+0x70]
   180c39d23:	8b 44 24 48          	mov    eax,DWORD PTR [rsp+0x48]
   180c39d27:	48 8d 54 24 60       	lea    rdx,[rsp+0x60]
   180c39d2c:	f2 0f 11 44 24 70    	movsd  QWORD PTR [rsp+0x70],xmm0
   180c39d32:	48 8d 4d 80          	lea    rcx,[rbp-0x80]
   180c39d36:	f2 0f 10 07          	movsd  xmm0,QWORD PTR [rdi]
   180c39d3a:	89 44 24 78          	mov    DWORD PTR [rsp+0x78],eax
   180c39d3e:	8b 47 08             	mov    eax,DWORD PTR [rdi+0x8]
   180c39d41:	f2 0f 11 44 24 60    	movsd  QWORD PTR [rsp+0x60],xmm0
   180c39d47:	89 44 24 68          	mov    DWORD PTR [rsp+0x68],eax
   180c39d4b:	e8 50 39 fd ff       	call   0x180c0d6a0
   180c39d50:	f2 0f 10 44 24 50    	movsd  xmm0,QWORD PTR [rsp+0x50]
   180c39d56:	4c 8d 44 24 70       	lea    r8,[rsp+0x70]
   180c39d5b:	8b 44 24 58          	mov    eax,DWORD PTR [rsp+0x58]
   180c39d5f:	48 8d 54 24 60       	lea    rdx,[rsp+0x60]
   180c39d64:	f2 0f 11 44 24 70    	movsd  QWORD PTR [rsp+0x70],xmm0
   180c39d6a:	48 8d 4d 80          	lea    rcx,[rbp-0x80]
   180c39d6e:	f2 0f 10 07          	movsd  xmm0,QWORD PTR [rdi]
   180c39d72:	89 44 24 78          	mov    DWORD PTR [rsp+0x78],eax
   180c39d76:	8b 47 08             	mov    eax,DWORD PTR [rdi+0x8]
   180c39d79:	f2 0f 11 44 24 60    	movsd  QWORD PTR [rsp+0x60],xmm0
   180c39d7f:	89 44 24 68          	mov    DWORD PTR [rsp+0x68],eax
   180c39d83:	e8 18 39 fd ff       	call   0x180c0d6a0
   180c39d88:	44 0f b6 4d 78       	movzx  r9d,BYTE PTR [rbp+0x78]
   180c39d8d:	48 8d 54 24 30       	lea    rdx,[rsp+0x30]
   180c39d92:	4c 8b 45 68          	mov    r8,QWORD PTR [rbp+0x68]
   180c39d96:	48 8b cf             	mov    rcx,rdi
   180c39d99:	e8 d2 f8 ff ff       	call   0x180c39670
   180c39d9e:	84 c0                	test   al,al
   180c39da0:	75 34                	jne    0x180c39dd6
   180c39da2:	44 0f b6 4d 78       	movzx  r9d,BYTE PTR [rbp+0x78]
   180c39da7:	48 8d 54 24 40       	lea    rdx,[rsp+0x40]
   180c39dac:	4c 8b 45 68          	mov    r8,QWORD PTR [rbp+0x68]
   180c39db0:	48 8b cf             	mov    rcx,rdi
   180c39db3:	e8 b8 f8 ff ff       	call   0x180c39670
   180c39db8:	84 c0                	test   al,al
   180c39dba:	75 1a                	jne    0x180c39dd6
   180c39dbc:	44 0f b6 4d 78       	movzx  r9d,BYTE PTR [rbp+0x78]
   180c39dc1:	48 8d 54 24 50       	lea    rdx,[rsp+0x50]
   180c39dc6:	4c 8b 45 68          	mov    r8,QWORD PTR [rbp+0x68]
   180c39dca:	48 8b cf             	mov    rcx,rdi
   180c39dcd:	e8 9e f8 ff ff       	call   0x180c39670
   180c39dd2:	84 c0                	test   al,al
   180c39dd4:	74 02                	je     0x180c39dd8
   180c39dd6:	b0 01                	mov    al,0x1
   180c39dd8:	4c 8d 9c 24 30 01 00 	lea    r11,[rsp+0x130]
   180c39ddf:	00 
   180c39de0:	41 0f 28 73 f0       	movaps xmm6,XMMWORD PTR [r11-0x10]
   180c39de5:	41 0f 28 7b e0       	movaps xmm7,XMMWORD PTR [r11-0x20]
   180c39dea:	45 0f 28 43 d0       	movaps xmm8,XMMWORD PTR [r11-0x30]
   180c39def:	45 0f 28 4b c0       	movaps xmm9,XMMWORD PTR [r11-0x40]
   180c39df4:	45 0f 28 53 b0       	movaps xmm10,XMMWORD PTR [r11-0x50]
   180c39df9:	45 0f 28 5b a0       	movaps xmm11,XMMWORD PTR [r11-0x60]
   180c39dfe:	45 0f 28 63 90       	movaps xmm12,XMMWORD PTR [r11-0x70]
   180c39e03:	45 0f 28 6b 80       	movaps xmm13,XMMWORD PTR [r11-0x80]
   180c39e08:	45 0f 28 b3 70 ff ff 	movaps xmm14,XMMWORD PTR [r11-0x90]
   180c39e0f:	ff 
   180c39e10:	49 8b e3             	mov    rsp,r11
   180c39e13:	41 5e                	pop    r14
   180c39e15:	5f                   	pop    rdi
   180c39e16:	5e                   	pop    rsi
   180c39e17:	5b                   	pop    rbx
   180c39e18:	5d                   	pop    rbp
   180c39e19:	c3                   	ret
