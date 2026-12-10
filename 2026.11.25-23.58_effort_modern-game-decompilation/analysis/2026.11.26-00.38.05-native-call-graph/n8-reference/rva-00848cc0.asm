
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180848cc0 <.text+0x847cc0>:
   180848cc0:	48 8b c4             	mov    rax,rsp
   180848cc3:	48 89 58 08          	mov    QWORD PTR [rax+0x8],rbx
   180848cc7:	48 89 70 10          	mov    QWORD PTR [rax+0x10],rsi
   180848ccb:	48 89 78 18          	mov    QWORD PTR [rax+0x18],rdi
   180848ccf:	55                   	push   rbp
   180848cd0:	48 8d 68 a1          	lea    rbp,[rax-0x5f]
   180848cd4:	48 81 ec a0 00 00 00 	sub    rsp,0xa0
   180848cdb:	0f 29 78 d8          	movaps XMMWORD PTR [rax-0x28],xmm7
   180848cdf:	48 8b d9             	mov    rbx,rcx
   180848ce2:	48 8b 89 68 18 00 00 	mov    rcx,QWORD PTR [rcx+0x1868]
   180848ce9:	0f 28 fa             	movaps xmm7,xmm2
   180848cec:	48 8b f2             	mov    rsi,rdx
   180848cef:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180848cf2:	ff 90 30 05 00 00    	call   QWORD PTR [rax+0x530]
   180848cf8:	84 c0                	test   al,al
   180848cfa:	75 0d                	jne    0x180848d09
   180848cfc:	48 c7 45 ff 4b 05 00 	mov    QWORD PTR [rbp-0x1],0x54b
   180848d03:	00 
   180848d04:	e9 11 01 00 00       	jmp    0x180848e1a
   180848d09:	48 8b 05 90 9a 41 03 	mov    rax,QWORD PTR [rip+0x3419a90]        # 0x183c627a0
   180848d10:	33 ff                	xor    edi,edi
   180848d12:	40 38 78 58          	cmp    BYTE PTR [rax+0x58],dil
   180848d16:	74 7b                	je     0x180848d93
   180848d18:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   180848d1b:	48 8d 55 f7          	lea    rdx,[rbp-0x9]
   180848d1f:	48 8b cb             	mov    rcx,rbx

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180848d22 <.text+0x847d22>:
   180848d22:	0f 29 b4 24 90 00 00 	movaps XMMWORD PTR [rsp+0x90],xmm6
   180848d29:	00 
   180848d2a:	ff 90 c8 05 00 00    	call   QWORD PTR [rax+0x5c8]
   180848d30:	f3 0f 10 35 48 e6 18 	movss  xmm6,DWORD PTR [rip+0x218e648]        # 0x1829d7380
   180848d37:	02 
   180848d38:	41 b9 ff 00 00 00    	mov    r9d,0xff
   180848d3e:	f3 0f 11 74 24 38    	movss  DWORD PTR [rsp+0x38],xmm6
   180848d44:	45 8b c1             	mov    r8d,r9d
   180848d47:	c6 44 24 30 01       	mov    BYTE PTR [rsp+0x30],0x1
   180848d4c:	48 8b d6             	mov    rdx,rsi
   180848d4f:	c7 44 24 28 64 00 00 	mov    DWORD PTR [rsp+0x28],0x64
   180848d56:	00 
   180848d57:	48 8b c8             	mov    rcx,rax
   180848d5a:	89 7c 24 20          	mov    DWORD PTR [rsp+0x20],edi
   180848d5e:	e8 5d 3e 56 01       	call   0x181dacbc0
   180848d63:	f3 0f 10 0d 9d 53 27 	movss  xmm1,DWORD PTR [rip+0x227539d]        # 0x182abe108
   180848d6a:	02 
   180848d6b:	41 b9 ff 00 00 00    	mov    r9d,0xff
   180848d71:	f3 0f 11 74 24 30    	movss  DWORD PTR [rsp+0x30],xmm6
   180848d77:	45 8b c1             	mov    r8d,r9d
   180848d7a:	c6 44 24 28 01       	mov    BYTE PTR [rsp+0x28],0x1
   180848d7f:	48 8b ce             	mov    rcx,rsi
   180848d82:	89 7c 24 20          	mov    DWORD PTR [rsp+0x20],edi
   180848d86:	e8 25 24 57 01       	call   0x181dbb1b0
   180848d8b:	0f 28 b4 24 90 00 00 	movaps xmm6,XMMWORD PTR [rsp+0x90]
   180848d92:	00 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180848d93 <.text+0x847d93>:
   180848d93:	8b 4e 08             	mov    ecx,DWORD PTR [rsi+0x8]
   180848d96:	48 8d 55 f7          	lea    rdx,[rbp-0x9]
   180848d9a:	48 8b 83 20 03 00 00 	mov    rax,QWORD PTR [rbx+0x320]
   180848da1:	0f 28 d7             	movaps xmm2,xmm7
   180848da4:	f2 0f 10 06          	movsd  xmm0,QWORD PTR [rsi]
   180848da8:	89 4d ff             	mov    DWORD PTR [rbp-0x1],ecx
   180848dab:	48 8b cb             	mov    rcx,rbx
   180848dae:	f2 0f 11 45 f7       	movsd  QWORD PTR [rbp-0x9],xmm0
   180848db3:	f3 0f 10 98 8c 0c 00 	movss  xmm3,DWORD PTR [rax+0xc8c]
   180848dba:	00 
   180848dbb:	e8 10 71 f9 ff       	call   0x1807dfed0
   180848dc0:	85 c0                	test   eax,eax
   180848dc2:	75 47                	jne    0x180848e0b
   180848dc4:	48 8d 05 f5 b2 30 02 	lea    rax,[rip+0x230b2f5]        # 0x182b540c0
   180848dcb:	48 c7 45 ff 5b 05 00 	mov    QWORD PTR [rbp-0x1],0x55b
   180848dd2:	00 
   180848dd3:	48 89 45 f7          	mov    QWORD PTR [rbp-0x9],rax
   180848dd7:	4c 8d 45 17          	lea    r8,[rbp+0x17]
   180848ddb:	0f 10 45 f7          	movups xmm0,XMMWORD PTR [rbp-0x9]
   180848ddf:	48 8d 05 3a b5 30 02 	lea    rax,[rip+0x230b53a]        # 0x182b54320
   180848de6:	ba 08 00 00 00       	mov    edx,0x8
   180848deb:	48 89 45 07          	mov    QWORD PTR [rbp+0x7],rax
   180848def:	48 8b cb             	mov    rcx,rbx
   180848df2:	f2 0f 10 4d 07       	movsd  xmm1,QWORD PTR [rbp+0x7]
   180848df7:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   180848dfa:	0f 29 45 17          	movaps XMMWORD PTR [rbp+0x17],xmm0
   180848dfe:	f2 0f 11 4d 27       	movsd  QWORD PTR [rbp+0x27],xmm1
   180848e03:	ff 90 68 0d 00 00    	call   QWORD PTR [rax+0xd68]
   180848e09:	eb 45                	jmp    0x180848e50
   180848e0b:	ff c8                	dec    eax
   180848e0d:	83 f8 01             	cmp    eax,0x1
   180848e10:	77 3e                	ja     0x180848e50
   180848e12:	48 c7 45 ff 63 05 00 	mov    QWORD PTR [rbp-0x1],0x563
   180848e19:	00 
   180848e1a:	48 8d 05 9f b2 30 02 	lea    rax,[rip+0x230b29f]        # 0x182b540c0
   180848e21:	33 d2                	xor    edx,edx
   180848e23:	48 89 45 f7          	mov    QWORD PTR [rbp-0x9],rax
   180848e27:	4c 8d 45 17          	lea    r8,[rbp+0x17]
   180848e2b:	0f 10 45 f7          	movups xmm0,XMMWORD PTR [rbp-0x9]
   180848e2f:	48 8d 05 ea b4 30 02 	lea    rax,[rip+0x230b4ea]        # 0x182b54320
   180848e36:	48 8b cb             	mov    rcx,rbx
   180848e39:	48 89 45 07          	mov    QWORD PTR [rbp+0x7],rax
   180848e3d:	f2 0f 10 4d 07       	movsd  xmm1,QWORD PTR [rbp+0x7]
   180848e42:	f2 0f 11 4d 27       	movsd  QWORD PTR [rbp+0x27],xmm1
   180848e47:	0f 29 45 17          	movaps XMMWORD PTR [rbp+0x17],xmm0
   180848e4b:	e8 40 d0 dc ff       	call   0x180615e90
   180848e50:	4c 8d 9c 24 a0 00 00 	lea    r11,[rsp+0xa0]
   180848e57:	00 
   180848e58:	49 8b 5b 10          	mov    rbx,QWORD PTR [r11+0x10]
   180848e5c:	49 8b 73 18          	mov    rsi,QWORD PTR [r11+0x18]
   180848e60:	49 8b 7b 20          	mov    rdi,QWORD PTR [r11+0x20]
   180848e64:	41 0f 28 7b e0       	movaps xmm7,XMMWORD PTR [r11-0x20]
   180848e69:	49 8b e3             	mov    rsp,r11
   180848e6c:	5d                   	pop    rbp
   180848e6d:	c3                   	ret
