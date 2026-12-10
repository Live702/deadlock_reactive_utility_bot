
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807aabd0 <.text+0x7a9bd0>:
   1807aabd0:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
   1807aabd5:	48 89 7c 24 10       	mov    QWORD PTR [rsp+0x10],rdi
   1807aabda:	55                   	push   rbp
   1807aabdb:	48 8b ec             	mov    rbp,rsp
   1807aabde:	48 83 ec 70          	sub    rsp,0x70
   1807aabe2:	48 8b d9             	mov    rbx,rcx
   1807aabe5:	48 8b fa             	mov    rdi,rdx
   1807aabe8:	41 0f bf c8          	movsx  ecx,r8w
   1807aabec:	85 c9                	test   ecx,ecx
   1807aabee:	74 75                	je     0x1807aac65
   1807aabf0:	83 f9 01             	cmp    ecx,0x1
   1807aabf3:	0f 85 37 01 00 00    	jne    0x1807aad30
   1807aabf9:	48 8b 8b 68 18 00 00 	mov    rcx,QWORD PTR [rbx+0x1868]
   1807aac00:	ba 59 00 00 00       	mov    edx,0x59
   1807aac05:	e8 e6 56 67 00       	call   0x180e202f0
   1807aac0a:	84 c0                	test   al,al
   1807aac0c:	74 3e                	je     0x1807aac4c
   1807aac0e:	48 8d 05 ab 94 3a 02 	lea    rax,[rip+0x23a94ab]        # 0x182b540c0
   1807aac15:	48 c7 45 d8 d0 02 00 	mov    QWORD PTR [rbp-0x28],0x2d0
   1807aac1c:	00 
   1807aac1d:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
   1807aac21:	4c 8d 45 b0          	lea    r8,[rbp-0x50]
   1807aac25:	0f 10 45 d0          	movups xmm0,XMMWORD PTR [rbp-0x30]
   1807aac29:	48 8d 05 78 95 3a 02 	lea    rax,[rip+0x23a9578]        # 0x182b541a8
   1807aac30:	33 d2                	xor    edx,edx
   1807aac32:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
   1807aac36:	48 8b cb             	mov    rcx,rbx
   1807aac39:	f2 0f 10 4d e0       	movsd  xmm1,QWORD PTR [rbp-0x20]
   1807aac3e:	f2 0f 11 4d c0       	movsd  QWORD PTR [rbp-0x40],xmm1
   1807aac43:	0f 29 45 b0          	movaps XMMWORD PTR [rbp-0x50],xmm0
   1807aac47:	e8 44 b2 e6 ff       	call   0x180615e90
   1807aac4c:	48 8b cb             	mov    rcx,rbx
   1807aac4f:	4c 8d 5c 24 70       	lea    r11,[rsp+0x70]
   1807aac54:	49 8b 5b 10          	mov    rbx,QWORD PTR [r11+0x10]
   1807aac58:	49 8b 7b 18          	mov    rdi,QWORD PTR [r11+0x18]
   1807aac5c:	49 8b e3             	mov    rsp,r11
   1807aac5f:	5d                   	pop    rbp
   1807aac60:	e9 eb 20 58 00       	jmp    0x180d2cd50
   1807aac65:	48 8b 8b 68 18 00 00 	mov    rcx,QWORD PTR [rbx+0x1868]
   1807aac6c:	ba 59 00 00 00       	mov    edx,0x59
   1807aac71:	e8 7a 56 67 00       	call   0x180e202f0
   1807aac76:	84 c0                	test   al,al
   1807aac78:	74 11                	je     0x1807aac8b
   1807aac7a:	48 b8 00 00 00 00 00 	movabs rax,0x1000000000000
   1807aac81:	00 01 00 
   1807aac84:	48 09 83 38 17 00 00 	or     QWORD PTR [rbx+0x1738],rax
   1807aac8b:	48 8b cb             	mov    rcx,rbx
   1807aac8e:	e8 3d 51 e4 ff       	call   0x1805efdd0
   1807aac93:	48 85 c0             	test   rax,rax
   1807aac96:	74 53                	je     0x1807aaceb
   1807aac98:	48 8b 8b 70 18 00 00 	mov    rcx,QWORD PTR [rbx+0x1870]
   1807aac9f:	48 8d 55 b0          	lea    rdx,[rbp-0x50]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807aaca3 <.text+0x7a9ca3>:
   1807aaca3:	0f 29 74 24 60       	movaps XMMWORD PTR [rsp+0x60],xmm6
   1807aaca8:	4c 8b c0             	mov    r8,rax
   1807aacab:	f3 0f 10 77 08       	movss  xmm6,DWORD PTR [rdi+0x8]
   1807aacb0:	e8 0b 3f 05 00       	call   0x1807febc0
   1807aacb5:	f2 0f 10 45 b0       	movsd  xmm0,QWORD PTR [rbp-0x50]
   1807aacba:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
   1807aacbe:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
   1807aacc1:	0f 28 d6             	movaps xmm2,xmm6
   1807aacc4:	48 8b cb             	mov    rcx,rbx
   1807aacc7:	f2 0f 11 45 d0       	movsd  QWORD PTR [rbp-0x30],xmm0
   1807aaccc:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
   1807aaccf:	e8 ec df 09 00       	call   0x180848cc0
   1807aacd4:	0f 28 74 24 60       	movaps xmm6,XMMWORD PTR [rsp+0x60]
   1807aacd9:	4c 8d 5c 24 70       	lea    r11,[rsp+0x70]
   1807aacde:	49 8b 5b 10          	mov    rbx,QWORD PTR [r11+0x10]
   1807aace2:	49 8b 7b 18          	mov    rdi,QWORD PTR [r11+0x18]
   1807aace6:	49 8b e3             	mov    rsp,r11
   1807aace9:	5d                   	pop    rbp
   1807aacea:	c3                   	ret

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807aaceb <.text+0x7a9ceb>:
   1807aaceb:	48 8d 05 ce 93 3a 02 	lea    rax,[rip+0x23a93ce]        # 0x182b540c0
   1807aacf2:	48 c7 45 d8 cb 02 00 	mov    QWORD PTR [rbp-0x28],0x2cb
   1807aacf9:	00 
   1807aacfa:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
   1807aacfe:	4c 8d 45 b0          	lea    r8,[rbp-0x50]
   1807aad02:	0f 10 45 d0          	movups xmm0,XMMWORD PTR [rbp-0x30]
   1807aad06:	48 8d 05 9b 94 3a 02 	lea    rax,[rip+0x23a949b]        # 0x182b541a8
   1807aad0d:	ba 05 00 00 00       	mov    edx,0x5
   1807aad12:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
   1807aad16:	48 8b cb             	mov    rcx,rbx
   1807aad19:	f2 0f 10 4d e0       	movsd  xmm1,QWORD PTR [rbp-0x20]
   1807aad1e:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   1807aad21:	0f 29 45 b0          	movaps XMMWORD PTR [rbp-0x50],xmm0
   1807aad25:	f2 0f 11 4d c0       	movsd  QWORD PTR [rbp-0x40],xmm1
   1807aad2a:	ff 90 68 0d 00 00    	call   QWORD PTR [rax+0xd68]
   1807aad30:	4c 8d 5c 24 70       	lea    r11,[rsp+0x70]
   1807aad35:	49 8b 5b 10          	mov    rbx,QWORD PTR [r11+0x10]
   1807aad39:	49 8b 7b 18          	mov    rdi,QWORD PTR [r11+0x18]
   1807aad3d:	49 8b e3             	mov    rsp,r11
   1807aad40:	5d                   	pop    rbp
   1807aad41:	c3                   	ret
