
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180830af0 <.text+0x82faf0>:
   180830af0:	48 8b c4             	mov    rax,rsp
   180830af3:	48 89 58 08          	mov    QWORD PTR [rax+0x8],rbx
   180830af7:	55                   	push   rbp
   180830af8:	56                   	push   rsi
   180830af9:	57                   	push   rdi
   180830afa:	48 8d 68 a1          	lea    rbp,[rax-0x5f]
   180830afe:	48 81 ec c0 00 00 00 	sub    rsp,0xc0
   180830b05:	0f 29 70 d8          	movaps XMMWORD PTR [rax-0x28],xmm6
   180830b09:	48 8b f9             	mov    rdi,rcx
   180830b0c:	0f 29 78 c8          	movaps XMMWORD PTR [rax-0x38],xmm7
   180830b10:	44 0f 29 40 b8       	movaps XMMWORD PTR [rax-0x48],xmm8
   180830b15:	44 0f 29 48 a8       	movaps XMMWORD PTR [rax-0x58],xmm9
   180830b1a:	48 8b 05 5f 1d 43 03 	mov    rax,QWORD PTR [rip+0x3431d5f]        # 0x183c62880
   180830b21:	8b 48 58             	mov    ecx,DWORD PTR [rax+0x58]
   180830b24:	85 c9                	test   ecx,ecx
   180830b26:	78 13                	js     0x180830b3b
   180830b28:	48 8b 05 41 1d 43 03 	mov    rax,QWORD PTR [rip+0x3431d41]        # 0x183c62870
   180830b2f:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   180830b33:	0f 85 a8 03 00 00    	jne    0x180830ee1
   180830b39:	85 c9                	test   ecx,ecx
   180830b3b:	0f 8f a0 03 00 00    	jg     0x180830ee1
   180830b41:	48 8b 8f 68 18 00 00 	mov    rcx,QWORD PTR [rdi+0x1868]
   180830b48:	48 85 c9             	test   rcx,rcx
   180830b4b:	74 12                	je     0x180830b5f
   180830b4d:	ba 0e 00 00 00       	mov    edx,0xe
   180830b52:	e8 99 f7 5e 00       	call   0x180e202f0
   180830b57:	84 c0                	test   al,al
   180830b59:	0f 85 82 03 00 00    	jne    0x180830ee1
   180830b5f:	48 8b 9f 68 18 00 00 	mov    rbx,QWORD PTR [rdi+0x1868]
   180830b66:	48 81 c3 e0 10 00 00 	add    rbx,0x10e0
   180830b6d:	74 21                	je     0x180830b90
   180830b6f:	48 8b cb             	mov    rcx,rbx
   180830b72:	e8 69 6b d2 ff       	call   0x1805576e0
   180830b77:	84 c0                	test   al,al
   180830b79:	0f 85 62 03 00 00    	jne    0x180830ee1
   180830b7f:	48 8b cb             	mov    rcx,rbx
   180830b82:	e8 69 50 d1 ff       	call   0x180545bf0
   180830b87:	48 85 c0             	test   rax,rax
   180830b8a:	0f 85 51 03 00 00    	jne    0x180830ee1
   180830b90:	48 8b 8f 68 18 00 00 	mov    rcx,QWORD PTR [rdi+0x1868]
   180830b97:	ba 15 00 00 00       	mov    edx,0x15
   180830b9c:	48 81 c1 e0 10 00 00 	add    rcx,0x10e0
   180830ba3:	e8 d8 19 d1 ff       	call   0x180542580
   180830ba8:	48 8b c8             	mov    rcx,rax
   180830bab:	c7 44 24 20 00 00 00 	mov    DWORD PTR [rsp+0x20],0x0
   180830bb2:	00 
   180830bb3:	4c 8d 0d 66 a8 0e 03 	lea    r9,[rip+0x30ea866]        # 0x18391b420
   180830bba:	33 d2                	xor    edx,edx
   180830bbc:	4c 8d 05 dd d6 08 03 	lea    r8,[rip+0x308d6dd]        # 0x1838be2a0
   180830bc3:	e8 88 e3 09 02       	call   0x1828cef50
   180830bc8:	48 8b f0             	mov    rsi,rax
   180830bcb:	48 85 c0             	test   rax,rax
   180830bce:	0f 84 0d 03 00 00    	je     0x180830ee1
   180830bd4:	80 b8 24 16 00 00 00 	cmp    BYTE PTR [rax+0x1624],0x0
   180830bdb:	0f 85 00 03 00 00    	jne    0x180830ee1
   180830be1:	48 8d 8f a8 17 00 00 	lea    rcx,[rdi+0x17a8]
   180830be8:	45 33 c9             	xor    r9d,r9d
   180830beb:	45 33 c0             	xor    r8d,r8d
   180830bee:	48 8d 55 d7          	lea    rdx,[rbp-0x29]
   180830bf2:	e8 49 f0 d9 01       	call   0x1825cfc40
   180830bf7:	48 8d 8f 6c 17 00 00 	lea    rcx,[rdi+0x176c]
   180830bfe:	e8 9d ab b7 ff       	call   0x1803ab7a0
   180830c03:	84 c0                	test   al,al
   180830c05:	0f 84 d6 02 00 00    	je     0x180830ee1
   180830c0b:	48 8d 8f 6c 17 00 00 	lea    rcx,[rdi+0x176c]
   180830c12:	e8 e9 ab b7 ff       	call   0x1803ab800
   180830c17:	48 8b c8             	mov    rcx,rax
   180830c1a:	48 8b 10             	mov    rdx,QWORD PTR [rax]
   180830c1d:	ff 92 38 05 00 00    	call   QWORD PTR [rdx+0x538]
   180830c23:	45 0f 57 c9          	xorps  xmm9,xmm9
   180830c27:	84 c0                	test   al,al
   180830c29:	74 4a                	je     0x180830c75
   180830c2b:	48 8b cf             	mov    rcx,rdi
   180830c2e:	e8 9d f1 db ff       	call   0x1805efdd0
   180830c33:	48 8b d0             	mov    rdx,rax
   180830c36:	48 8d 8f 6c 17 00 00 	lea    rcx,[rdi+0x176c]
   180830c3d:	e8 fe a9 b7 ff       	call   0x1803ab640
   180830c42:	84 c0                	test   al,al
   180830c44:	74 2f                	je     0x180830c75
   180830c46:	48 8b 05 b3 1b 43 03 	mov    rax,QWORD PTR [rip+0x3431bb3]        # 0x183c62800
   180830c4d:	48 8b cf             	mov    rcx,rdi
   180830c50:	f3 0f 10 70 58       	movss  xmm6,DWORD PTR [rax+0x58]
   180830c55:	e8 06 39 50 00       	call   0x180d34560
   180830c5a:	48 8b c8             	mov    rcx,rax
   180830c5d:	e8 fe 34 fd ff       	call   0x180804160
   180830c62:	44 0f 2f c8          	comiss xmm9,xmm0
   180830c66:	0f 87 75 02 00 00    	ja     0x180830ee1
   180830c6c:	0f 2f f0             	comiss xmm6,xmm0
   180830c6f:	0f 87 6c 02 00 00    	ja     0x180830ee1
   180830c75:	48 8d 8f 6c 17 00 00 	lea    rcx,[rdi+0x176c]
   180830c7c:	e8 af 12 a2 ff       	call   0x180251f30
   180830c81:	48 8b 8f 68 18 00 00 	mov    rcx,QWORD PTR [rdi+0x1868]
   180830c88:	48 8b d8             	mov    rbx,rax
   180830c8b:	48 8b 11             	mov    rdx,QWORD PTR [rcx]
   180830c8e:	4c 8b 82 c8 05 00 00 	mov    r8,QWORD PTR [rdx+0x5c8]
   180830c95:	48 8d 55 e7          	lea    rdx,[rbp-0x19]
   180830c99:	41 ff d0             	call   r8
   180830c9c:	45 33 c0             	xor    r8d,r8d
   180830c9f:	48 8b d3             	mov    rdx,rbx
   180830ca2:	48 8b c8             	mov    rcx,rax
   180830ca5:	e8 76 91 40 00       	call   0x180c39e20
   180830caa:	84 c0                	test   al,al
   180830cac:	74 22                	je     0x180830cd0
   180830cae:	48 8b 57 10          	mov    rdx,QWORD PTR [rdi+0x10]
   180830cb2:	48 8d 4d 6f          	lea    rcx,[rbp+0x6f]
   180830cb6:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   180830cb9:	e8 62 d6 1d 00       	call   0x180a0e320
   180830cbe:	f3 0f 10 45 6f       	movss  xmm0,DWORD PTR [rbp+0x6f]
   180830cc3:	48 8d 9f 68 17 00 00 	lea    rbx,[rdi+0x1768]
   180830cca:	f3 0f 11 03          	movss  DWORD PTR [rbx],xmm0
   180830cce:	eb 07                	jmp    0x180830cd7
   180830cd0:	48 8d 9f 68 17 00 00 	lea    rbx,[rdi+0x1768]
   180830cd7:	48 8d 0d 0a 1b 43 03 	lea    rcx,[rip+0x3431b0a]        # 0x183c627e8
   180830cde:	e8 2d ac a3 ff       	call   0x18026b910
   180830ce3:	0f 28 d0             	movaps xmm2,xmm0
   180830ce6:	48 8d 4d 7f          	lea    rcx,[rbp+0x7f]
   180830cea:	48 8b d3             	mov    rdx,rbx
   180830ced:	e8 8e 13 a2 ff       	call   0x180252080
   180830cf2:	48 8b 57 10          	mov    rdx,QWORD PTR [rdi+0x10]
   180830cf6:	48 8d 4d 77          	lea    rcx,[rbp+0x77]
   180830cfa:	48 8b d8             	mov    rbx,rax
   180830cfd:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   180830d00:	e8 1b d6 1d 00       	call   0x180a0e320
   180830d05:	4c 8d 45 77          	lea    r8,[rbp+0x77]
   180830d09:	48 8b cb             	mov    rcx,rbx
   180830d0c:	48 8d 55 6f          	lea    rdx,[rbp+0x6f]
   180830d10:	e8 ab 2c a2 ff       	call   0x1802539c0
   180830d15:	80 38 ff             	cmp    BYTE PTR [rax],0xff
   180830d18:	0f 84 c3 01 00 00    	je     0x180830ee1
   180830d1e:	48 8d 0d 83 1a 43 03 	lea    rcx,[rip+0x3431a83]        # 0x183c627a8

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180830d25 <.text+0x82fd25>:
   180830d25:	44 0f 29 54 24 70    	movaps XMMWORD PTR [rsp+0x70],xmm10
   180830d2b:	e8 e0 ab a3 ff       	call   0x18026b910
   180830d30:	48 8b 8f 68 18 00 00 	mov    rcx,QWORD PTR [rdi+0x1868]
   180830d37:	48 8d 55 c7          	lea    rdx,[rbp-0x39]
   180830d3b:	45 33 c9             	xor    r9d,r9d
   180830d3e:	45 33 c0             	xor    r8d,r8d
   180830d41:	44 0f 28 d0          	movaps xmm10,xmm0
   180830d45:	e8 36 aa 34 00       	call   0x180b7b780
   180830d4a:	48 8d 8f 6c 17 00 00 	lea    rcx,[rdi+0x176c]
   180830d51:	e8 aa aa b7 ff       	call   0x1803ab800
   180830d56:	41 b1 01             	mov    r9b,0x1
   180830d59:	4c 8d 45 c7          	lea    r8,[rbp-0x39]
   180830d5d:	48 8d 55 e7          	lea    rdx,[rbp-0x19]
   180830d61:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   180830d64:	4c 8b 91 10 06 00 00 	mov    r10,QWORD PTR [rcx+0x610]
   180830d6b:	48 8b c8             	mov    rcx,rax
   180830d6e:	41 ff d2             	call   r10
   180830d71:	f3 0f 10 70 04       	movss  xmm6,DWORD PTR [rax+0x4]
   180830d76:	f3 44 0f 10 40 08    	movss  xmm8,DWORD PTR [rax+0x8]
   180830d7c:	f3 0f 10 38          	movss  xmm7,DWORD PTR [rax]
   180830d80:	f3 0f 5c 75 cb       	subss  xmm6,DWORD PTR [rbp-0x35]
   180830d85:	f3 44 0f 5c 45 cf    	subss  xmm8,DWORD PTR [rbp-0x31]
   180830d8b:	f3 0f 5c 7d c7       	subss  xmm7,DWORD PTR [rbp-0x39]
   180830d90:	0f 28 d6             	movaps xmm2,xmm6
   180830d93:	f3 0f 11 75 bb       	movss  DWORD PTR [rbp-0x45],xmm6
   180830d98:	41 0f 28 c0          	movaps xmm0,xmm8
   180830d9c:	f3 0f 59 d6          	mulss  xmm2,xmm6
   180830da0:	f3 41 0f 59 c0       	mulss  xmm0,xmm8
   180830da5:	0f 28 cf             	movaps xmm1,xmm7
   180830da8:	f3 0f 59 cf          	mulss  xmm1,xmm7
   180830dac:	f3 0f 58 d0          	addss  xmm2,xmm0
   180830db0:	f3 0f 11 7d b7       	movss  DWORD PTR [rbp-0x49],xmm7
   180830db5:	0f 57 c0             	xorps  xmm0,xmm0
   180830db8:	f3 44 0f 11 45 bf    	movss  DWORD PTR [rbp-0x41],xmm8
   180830dbe:	f3 0f 58 d1          	addss  xmm2,xmm1
   180830dc2:	0f 2e c2             	ucomiss xmm0,xmm2
   180830dc5:	77 09                	ja     0x180830dd0
   180830dc7:	0f 57 c0             	xorps  xmm0,xmm0
   180830dca:	f3 0f 51 c2          	sqrtss xmm0,xmm2
   180830dce:	eb 08                	jmp    0x180830dd8
   180830dd0:	0f 28 c2             	movaps xmm0,xmm2
   180830dd3:	e8 40 b2 0a 02       	call   0x1828dc018
   180830dd8:	f3 0f 10 0d 0c 65 1a 	movss  xmm1,DWORD PTR [rip+0x21a650c]        # 0x1829d72ec
   180830ddf:	02 
   180830de0:	0f 2f c8             	comiss xmm1,xmm0
   180830de3:	77 34                	ja     0x180830e19
   180830de5:	0f 2f 05 04 66 1a 02 	comiss xmm0,DWORD PTR [rip+0x21a6604]        # 0x1829d73f0
   180830dec:	77 2b                	ja     0x180830e19
   180830dee:	f3 0f 10 0d 5e 65 1a 	movss  xmm1,DWORD PTR [rip+0x21a655e]        # 0x1829d7354
   180830df5:	02 
   180830df6:	f3 0f 5e c8          	divss  xmm1,xmm0
   180830dfa:	f3 0f 59 f9          	mulss  xmm7,xmm1
   180830dfe:	f3 0f 59 f1          	mulss  xmm6,xmm1
   180830e02:	f3 44 0f 59 c1       	mulss  xmm8,xmm1
   180830e07:	f3 0f 11 7d b7       	movss  DWORD PTR [rbp-0x49],xmm7
   180830e0c:	f3 0f 11 75 bb       	movss  DWORD PTR [rbp-0x45],xmm6
   180830e11:	f3 44 0f 11 45 bf    	movss  DWORD PTR [rbp-0x41],xmm8
   180830e17:	eb 3d                	jmp    0x180830e56
   180830e19:	41 0f 2e c1          	ucomiss xmm0,xmm9
   180830e1d:	7a 1e                	jp     0x180830e3d
   180830e1f:	75 1c                	jne    0x180830e3d
   180830e21:	0f 57 ff             	xorps  xmm7,xmm7
   180830e24:	0f 57 f6             	xorps  xmm6,xmm6
   180830e27:	45 0f 57 c0          	xorps  xmm8,xmm8
   180830e2b:	f3 0f 11 7d b7       	movss  DWORD PTR [rbp-0x49],xmm7
   180830e30:	f3 0f 11 75 bb       	movss  DWORD PTR [rbp-0x45],xmm6
   180830e35:	f3 44 0f 11 45 bf    	movss  DWORD PTR [rbp-0x41],xmm8
   180830e3b:	eb 19                	jmp    0x180830e56
   180830e3d:	48 8d 4d b7          	lea    rcx,[rbp-0x49]
   180830e41:	e8 ea 02 da 01       	call   0x1825d1130
   180830e46:	f3 44 0f 10 45 bf    	movss  xmm8,DWORD PTR [rbp-0x41]
   180830e4c:	f3 0f 10 75 bb       	movss  xmm6,DWORD PTR [rbp-0x45]
   180830e51:	f3 0f 10 7d b7       	movss  xmm7,DWORD PTR [rbp-0x49]
   180830e56:	f3 0f 10 55 db       	movss  xmm2,DWORD PTR [rbp-0x25]
   180830e5b:	f3 0f 10 45 df       	movss  xmm0,DWORD PTR [rbp-0x21]
   180830e60:	f3 0f 10 4d d7       	movss  xmm1,DWORD PTR [rbp-0x29]
   180830e65:	f3 0f 59 d6          	mulss  xmm2,xmm6
   180830e69:	f3 41 0f 59 c0       	mulss  xmm0,xmm8
   180830e6e:	f3 0f 59 cf          	mulss  xmm1,xmm7
   180830e72:	f3 0f 58 d0          	addss  xmm2,xmm0
   180830e76:	f3 0f 58 d1          	addss  xmm2,xmm1
   180830e7a:	44 0f 2f d2          	comiss xmm10,xmm2
   180830e7e:	44 0f 28 54 24 70    	movaps xmm10,XMMWORD PTR [rsp+0x70]
   180830e84:	77 5b                	ja     0x180830ee1

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180830e86 <.text+0x82fe86>:
   180830e86:	48 83 8f 30 17 00 00 	or     QWORD PTR [rdi+0x1730],0x1
   180830e8d:	01 
   180830e8e:	0f 57 c0             	xorps  xmm0,xmm0
   180830e91:	f3 0f 59 f6          	mulss  xmm6,xmm6
   180830e95:	f3 45 0f 59 c0       	mulss  xmm8,xmm8
   180830e9a:	f3 0f 59 ff          	mulss  xmm7,xmm7
   180830e9e:	f3 41 0f 58 f0       	addss  xmm6,xmm8
   180830ea3:	f3 0f 58 f7          	addss  xmm6,xmm7
   180830ea7:	0f 2e c6             	ucomiss xmm0,xmm6
   180830eaa:	77 06                	ja     0x180830eb2
   180830eac:	f3 0f 51 f6          	sqrtss xmm6,xmm6
   180830eb0:	eb 0b                	jmp    0x180830ebd
   180830eb2:	0f 28 c6             	movaps xmm0,xmm6
   180830eb5:	e8 5e b1 0a 02       	call   0x1828dc018
   180830eba:	0f 28 f0             	movaps xmm6,xmm0
   180830ebd:	48 8b ce             	mov    rcx,rsi
   180830ec0:	e8 4b dc a3 ff       	call   0x18026eb10
   180830ec5:	f3 0f 59 05 63 64 1a 	mulss  xmm0,DWORD PTR [rip+0x21a6463]        # 0x1829d7330
   180830ecc:	02 
   180830ecd:	0f 2f f0             	comiss xmm6,xmm0
   180830ed0:	76 0b                	jbe    0x180830edd
   180830ed2:	48 81 8f 30 17 00 00 	or     QWORD PTR [rdi+0x1730],0x800
   180830ed9:	00 08 00 00 
   180830edd:	b0 01                	mov    al,0x1
   180830edf:	eb 02                	jmp    0x180830ee3
   180830ee1:	32 c0                	xor    al,al
   180830ee3:	4c 8d 9c 24 c0 00 00 	lea    r11,[rsp+0xc0]
   180830eea:	00 
   180830eeb:	49 8b 5b 20          	mov    rbx,QWORD PTR [r11+0x20]
   180830eef:	41 0f 28 73 f0       	movaps xmm6,XMMWORD PTR [r11-0x10]
   180830ef4:	41 0f 28 7b e0       	movaps xmm7,XMMWORD PTR [r11-0x20]
   180830ef9:	45 0f 28 43 d0       	movaps xmm8,XMMWORD PTR [r11-0x30]
   180830efe:	45 0f 28 4b c0       	movaps xmm9,XMMWORD PTR [r11-0x40]
   180830f03:	49 8b e3             	mov    rsp,r11
   180830f06:	5f                   	pop    rdi
   180830f07:	5e                   	pop    rsi
   180830f08:	5d                   	pop    rbp
   180830f09:	c3                   	ret
