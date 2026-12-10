
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180803e20 <.text+0x802e20>:
   180803e20:	48 89 74 24 18       	mov    QWORD PTR [rsp+0x18],rsi
   180803e25:	57                   	push   rdi
   180803e26:	48 83 ec 30          	sub    rsp,0x30
   180803e2a:	48 8b f1             	mov    rsi,rcx
   180803e2d:	33 ff                	xor    edi,edi
   180803e2f:	e8 0c 07 04 00       	call   0x180844540
   180803e34:	84 c0                	test   al,al
   180803e36:	74 0b                	je     0x180803e43
   180803e38:	48 8b ce             	mov    rcx,rsi
   180803e3b:	e8 90 bf de ff       	call   0x1805efdd0
   180803e40:	48 8b f8             	mov    rdi,rax
   180803e43:	48 8b 8e 68 18 00 00 	mov    rcx,QWORD PTR [rsi+0x1868]
   180803e4a:	48 8b 11             	mov    rdx,QWORD PTR [rcx]
   180803e4d:	ff 92 48 06 00 00    	call   QWORD PTR [rdx+0x648]
   180803e53:	48 85 c0             	test   rax,rax
   180803e56:	0f 84 3b 01 00 00    	je     0x180803f97
   180803e5c:	48 8d 8e 08 0e 00 00 	lea    rcx,[rsi+0xe08]
   180803e63:	45 33 c0             	xor    r8d,r8d
   180803e66:	48 8d 54 24 40       	lea    rdx,[rsp+0x40]
   180803e6b:	e8 d0 8f ee ff       	call   0x1806ece40
   180803e70:	48 8b 44 24 40       	mov    rax,QWORD PTR [rsp+0x40]
   180803e75:	48 3b 05 b4 ea 45 03 	cmp    rax,QWORD PTR [rip+0x345eab4]        # 0x183c62930
   180803e7c:	74 16                	je     0x180803e94
   180803e7e:	48 3b 05 73 ea 45 03 	cmp    rax,QWORD PTR [rip+0x345ea73]        # 0x183c628f8
   180803e85:	74 0d                	je     0x180803e94
   180803e87:	48 3b 05 7a ea 45 03 	cmp    rax,QWORD PTR [rip+0x345ea7a]        # 0x183c62908
   180803e8e:	0f 85 03 01 00 00    	jne    0x180803f97

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180803e94 <.text+0x802e94>:
   180803e94:	0f 29 74 24 20       	movaps XMMWORD PTR [rsp+0x20],xmm6
   180803e99:	f3 0f 10 35 6b 35 1d 	movss  xmm6,DWORD PTR [rip+0x21d356b]        # 0x1829d740c
   180803ea0:	02 
   180803ea1:	48 85 ff             	test   rdi,rdi
   180803ea4:	74 58                	je     0x180803efe
   180803ea6:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   180803ea9:	48 8b cf             	mov    rcx,rdi
   180803eac:	ff 90 30 05 00 00    	call   QWORD PTR [rax+0x530]
   180803eb2:	84 c0                	test   al,al
   180803eb4:	74 48                	je     0x180803efe
   180803eb6:	48 8b cf             	mov    rcx,rdi

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180803eb9 <.text+0x802eb9>:
   180803eb9:	48 89 5c 24 48       	mov    QWORD PTR [rsp+0x48],rbx
   180803ebe:	e8 cd 8c 61 00       	call   0x180e1cb90
   180803ec3:	48 8b ce             	mov    rcx,rsi
   180803ec6:	48 8b d8             	mov    rbx,rax
   180803ec9:	e8 c2 8c 61 00       	call   0x180e1cb90
   180803ece:	f3 0f 10 4b 04       	movss  xmm1,DWORD PTR [rbx+0x4]
   180803ed3:	f3 0f 10 03          	movss  xmm0,DWORD PTR [rbx]
   180803ed7:	48 8b 5c 24 48       	mov    rbx,QWORD PTR [rsp+0x48]
   180803edc:	f3 0f 5c 48 04       	subss  xmm1,DWORD PTR [rax+0x4]
   180803ee1:	f3 0f 5c 00          	subss  xmm0,DWORD PTR [rax]
   180803ee5:	f3 0f 59 c9          	mulss  xmm1,xmm1
   180803ee9:	f3 0f 59 c0          	mulss  xmm0,xmm0
   180803eed:	f3 0f 58 c8          	addss  xmm1,xmm0
   180803ef1:	0f 28 f1             	movaps xmm6,xmm1
   180803ef4:	f3 0f 11 4c 24 40    	movss  DWORD PTR [rsp+0x40],xmm1
   180803efa:	f3 0f 51 f1          	sqrtss xmm6,xmm1

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180803efe <.text+0x802efe>:
   180803efe:	48 8b 8e 70 18 00 00 	mov    rcx,QWORD PTR [rsi+0x1870]
   180803f05:	48 8d 54 24 40       	lea    rdx,[rsp+0x40]
   180803f0a:	0f 28 d6             	movaps xmm2,xmm6
   180803f0d:	e8 1e 6b ff ff       	call   0x1807faa30
   180803f12:	8b 44 24 40          	mov    eax,DWORD PTR [rsp+0x40]
   180803f16:	0f 28 74 24 20       	movaps xmm6,XMMWORD PTR [rsp+0x20]
   180803f1b:	83 f8 ff             	cmp    eax,0xffffffff
   180803f1e:	74 77                	je     0x180803f97

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180803f20 <.text+0x802f20>:
   180803f20:	4c 8b 05 29 80 1c 03 	mov    r8,QWORD PTR [rip+0x31c8029]        # 0x1839cbf50
   180803f27:	4d 85 c0             	test   r8,r8
   180803f2a:	74 6b                	je     0x180803f97
   180803f2c:	83 f8 fe             	cmp    eax,0xfffffffe
   180803f2f:	74 66                	je     0x180803f97
   180803f31:	8b d0                	mov    edx,eax
   180803f33:	81 e2 ff 7f 00 00    	and    edx,0x7fff
   180803f39:	8b ca                	mov    ecx,edx
   180803f3b:	48 c1 e9 09          	shr    rcx,0x9
   180803f3f:	4d 8b 0c c8          	mov    r9,QWORD PTR [r8+rcx*8]
   180803f43:	4d 85 c9             	test   r9,r9
   180803f46:	74 4f                	je     0x180803f97
   180803f48:	8b ca                	mov    ecx,edx
   180803f4a:	81 e1 ff 01 00 00    	and    ecx,0x1ff
   180803f50:	48 6b d1 70          	imul   rdx,rcx,0x70
   180803f54:	49 03 d1             	add    rdx,r9
   180803f57:	74 3e                	je     0x180803f97
   180803f59:	39 42 10             	cmp    DWORD PTR [rdx+0x10],eax
   180803f5c:	75 39                	jne    0x180803f97
   180803f5e:	83 f8 fe             	cmp    eax,0xfffffffe
   180803f61:	74 32                	je     0x180803f95
   180803f63:	8b c8                	mov    ecx,eax
   180803f65:	81 e1 ff 7f 00 00    	and    ecx,0x7fff
   180803f6b:	8b d1                	mov    edx,ecx
   180803f6d:	81 e1 ff 01 00 00    	and    ecx,0x1ff
   180803f73:	48 6b f9 70          	imul   rdi,rcx,0x70
   180803f77:	48 c1 ea 09          	shr    rdx,0x9
   180803f7b:	49 03 3c d0          	add    rdi,QWORD PTR [r8+rdx*8]
   180803f7f:	39 47 10             	cmp    DWORD PTR [rdi+0x10],eax
   180803f82:	75 11                	jne    0x180803f95
   180803f84:	48 8b 3f             	mov    rdi,QWORD PTR [rdi]
   180803f87:	48 8b c7             	mov    rax,rdi
   180803f8a:	48 8b 74 24 50       	mov    rsi,QWORD PTR [rsp+0x50]
   180803f8f:	48 83 c4 30          	add    rsp,0x30
   180803f93:	5f                   	pop    rdi
   180803f94:	c3                   	ret
   180803f95:	33 ff                	xor    edi,edi
   180803f97:	48 8b 74 24 50       	mov    rsi,QWORD PTR [rsp+0x50]
   180803f9c:	48 8b c7             	mov    rax,rdi
   180803f9f:	48 83 c4 30          	add    rsp,0x30
   180803fa3:	5f                   	pop    rdi
   180803fa4:	c3                   	ret
