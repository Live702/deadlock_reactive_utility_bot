
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018084b890 <.text+0x84a890>:
   18084b890:	4c 8b dc             	mov    r11,rsp
   18084b893:	55                   	push   rbp
   18084b894:	57                   	push   rdi
   18084b895:	49 8d ab 98 fe ff ff 	lea    rbp,[r11-0x168]
   18084b89c:	48 81 ec 58 02 00 00 	sub    rsp,0x258
   18084b8a3:	48 8b 05 e6 6f 41 03 	mov    rax,QWORD PTR [rip+0x3416fe6]        # 0x183c62890
   18084b8aa:	48 8b f9             	mov    rdi,rcx
   18084b8ad:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   18084b8b1:	0f 85 24 06 00 00    	jne    0x18084bedb

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018084b8b7 <.text+0x84a8b7>:
   18084b8b7:	49 89 5b 08          	mov    QWORD PTR [r11+0x8],rbx
   18084b8bb:	0f 57 c0             	xorps  xmm0,xmm0
   18084b8be:	49 89 73 e8          	mov    QWORD PTR [r11-0x18],rsi

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018084b8c2 <.text+0x84a8c2>:
   18084b8c2:	4d 89 63 e0          	mov    QWORD PTR [r11-0x20],r12
   18084b8c6:	4d 89 6b d8          	mov    QWORD PTR [r11-0x28],r13
   18084b8ca:	4d 89 73 d0          	mov    QWORD PTR [r11-0x30],r14
   18084b8ce:	4d 89 7b c8          	mov    QWORD PTR [r11-0x38],r15

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018084b8d2 <.text+0x84a8d2>:
   18084b8d2:	41 0f 29 73 b8       	movaps XMMWORD PTR [r11-0x48],xmm6
   18084b8d7:	41 0f 29 7b a8       	movaps XMMWORD PTR [r11-0x58],xmm7
   18084b8dc:	0f 57 ff             	xorps  xmm7,xmm7

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018084b8df <.text+0x84a8df>:
   18084b8df:	45 0f 29 43 98       	movaps XMMWORD PTR [r11-0x68],xmm8
   18084b8e4:	f3 44 0f 10 05 ef ba 	movss  xmm8,DWORD PTR [rip+0x218baef]        # 0x1829d73dc
   18084b8eb:	18 02 
   18084b8ed:	45 0f 29 4b 88       	movaps XMMWORD PTR [r11-0x78],xmm9
   18084b8f2:	41 0f 28 c8          	movaps xmm1,xmm8
   18084b8f6:	45 0f 29 93 78 ff ff 	movaps XMMWORD PTR [r11-0x88],xmm10
   18084b8fd:	ff 
   18084b8fe:	45 0f 29 9b 68 ff ff 	movaps XMMWORD PTR [r11-0x98],xmm11
   18084b905:	ff 
   18084b906:	45 0f 29 a3 58 ff ff 	movaps XMMWORD PTR [r11-0xa8],xmm12
   18084b90d:	ff 
   18084b90e:	45 0f 29 ab 48 ff ff 	movaps XMMWORD PTR [r11-0xb8],xmm13
   18084b915:	ff 
   18084b916:	45 0f 29 b3 38 ff ff 	movaps XMMWORD PTR [r11-0xc8],xmm14
   18084b91d:	ff 
   18084b91e:	45 0f 29 bb 28 ff ff 	movaps XMMWORD PTR [r11-0xd8],xmm15
   18084b925:	ff 
   18084b926:	ff 15 04 79 15 02    	call   QWORD PTR [rip+0x2157904]        # 0x1829a3230
   18084b92c:	f3 44 0f 10 2d 37 91 	movss  xmm13,DWORD PTR [rip+0x22c9137]        # 0x182b14a6c
   18084b933:	2c 02 
   18084b935:	4c 8d 3d 44 db 17 02 	lea    r15,[rip+0x217db44]        # 0x1829c9480
   18084b93c:	f3 44 0f 10 15 db ba 	movss  xmm10,DWORD PTR [rip+0x218badb]        # 0x1829d7420
   18084b943:	18 02 
   18084b945:	0f 28 f0             	movaps xmm6,xmm0
   18084b948:	f3 44 0f 10 0d 83 ba 	movss  xmm9,DWORD PTR [rip+0x218ba83]        # 0x1829d73d4
   18084b94f:	18 02 
   18084b951:	44 0f 28 e0          	movaps xmm12,xmm0
   18084b955:	f3 44 0f 10 35 9e b9 	movss  xmm14,DWORD PTR [rip+0x218b99e]        # 0x1829d72fc
   18084b95c:	18 02 
   18084b95e:	45 0f 57 db          	xorps  xmm11,xmm11
   18084b962:	f3 44 0f 10 3d c5 b9 	movss  xmm15,DWORD PTR [rip+0x218b9c5]        # 0x1829d7330
   18084b969:	18 02 
   18084b96b:	33 db                	xor    ebx,ebx
   18084b96d:	41 be 04 00 00 00    	mov    r14d,0x4
   18084b973:	49 bd 00 00 00 00 08 	movabs r13,0x800000000
   18084b97a:	00 00 00 
   18084b97d:	0f 1f 00             	nop    DWORD PTR [rax]
   18084b980:	48 8d 4d e0          	lea    rcx,[rbp-0x20]
   18084b984:	e8 e7 39 a0 ff       	call   0x18024f370
   18084b989:	48 8d 4d b0          	lea    rcx,[rbp-0x50]
   18084b98d:	48 89 5d 00          	mov    QWORD PTR [rbp+0x0],rbx
   18084b991:	48 89 5d 08          	mov    QWORD PTR [rbp+0x8],rbx
   18084b995:	48 89 5d 10          	mov    QWORD PTR [rbp+0x10],rbx
   18084b999:	c7 45 24 00 00 00 07 	mov    DWORD PTR [rbp+0x24],0x7000000
   18084b9a0:	89 5d 18             	mov    DWORD PTR [rbp+0x18],ebx
   18084b9a3:	c7 45 1c ff ff ff ff 	mov    DWORD PTR [rbp+0x1c],0xffffffff
   18084b9aa:	89 5d 20             	mov    DWORD PTR [rbp+0x20],ebx
   18084b9ad:	48 c7 45 60 ff ff ff 	mov    QWORD PTR [rbp+0x60],0xffffffffffffffff
   18084b9b4:	ff 
   18084b9b5:	e8 f6 04 dc 01       	call   0x18260beb0
   18084b9ba:	0f b6 44 24 79       	movzx  eax,BYTE PTR [rsp+0x79]
   18084b9bf:	48 8b b7 68 18 00 00 	mov    rsi,QWORD PTR [rdi+0x1868]
   18084b9c6:	24 c9                	and    al,0xc9
   18084b9c8:	0c 49                	or     al,0x49
   18084b9ca:	48 89 5c 24 50       	mov    QWORD PTR [rsp+0x50],rbx
   18084b9cf:	48 8b ce             	mov    rcx,rsi
   18084b9d2:	88 44 24 79          	mov    BYTE PTR [rsp+0x79],al
   18084b9d6:	48 89 5c 24 58       	mov    QWORD PTR [rsp+0x58],rbx
   18084b9db:	48 c7 44 24 60 ff ff 	mov    QWORD PTR [rsp+0x60],0xffffffffffffffff
   18084b9e2:	ff ff 
   18084b9e4:	48 c7 44 24 68 ff ff 	mov    QWORD PTR [rsp+0x68],0xffffffffffffffff
   18084b9eb:	ff ff 
   18084b9ed:	89 5c 24 70          	mov    DWORD PTR [rsp+0x70],ebx
   18084b9f1:	c7 44 24 74 ff ff 00 	mov    DWORD PTR [rsp+0x74],0xf00ffff
   18084b9f8:	0f 
   18084b9f9:	4c 89 7c 24 40       	mov    QWORD PTR [rsp+0x40],r15
   18084b9fe:	88 5d 80             	mov    BYTE PTR [rbp-0x80],bl
   18084ba01:	c6 44 24 78 03       	mov    BYTE PTR [rsp+0x78],0x3
   18084ba06:	48 c7 44 24 48 01 30 	mov    QWORD PTR [rsp+0x48],0xc3001
   18084ba0d:	0c 00 
   18084ba0f:	e8 5c 65 40 01       	call   0x181c51f70
   18084ba14:	48 8b ce             	mov    rcx,rsi
   18084ba17:	89 44 24 60          	mov    DWORD PTR [rsp+0x60],eax
   18084ba1b:	e8 b0 2a 41 01       	call   0x181c5e4d0
   18084ba20:	66 89 44 24 70       	mov    WORD PTR [rsp+0x70],ax
   18084ba25:	48 85 f6             	test   rsi,rsi
   18084ba28:	0f 84 8b 00 00 00    	je     0x18084bab9
   18084ba2e:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   18084ba31:	48 8b ce             	mov    rcx,rsi
   18084ba34:	ff 90 28 02 00 00    	call   QWORD PTR [rax+0x228]
   18084ba3a:	48 85 c0             	test   rax,rax
   18084ba3d:	74 12                	je     0x18084ba51
   18084ba3f:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   18084ba42:	48 8b ce             	mov    rcx,rsi
   18084ba45:	ff 90 28 02 00 00    	call   QWORD PTR [rax+0x228]
   18084ba4b:	f6 40 5a 04          	test   BYTE PTR [rax+0x5a],0x4
   18084ba4f:	75 68                	jne    0x18084bab9
   18084ba51:	8b 96 ec 03 00 00    	mov    edx,DWORD PTR [rsi+0x3ec]
   18084ba57:	83 fa ff             	cmp    edx,0xffffffff
   18084ba5a:	74 53                	je     0x18084baaf
   18084ba5c:	4c 8b 05 ed 04 18 03 	mov    r8,QWORD PTR [rip+0x31804ed]        # 0x1839cbf50
   18084ba63:	4d 85 c0             	test   r8,r8
   18084ba66:	74 47                	je     0x18084baaf
   18084ba68:	83 fa fe             	cmp    edx,0xfffffffe
   18084ba6b:	74 30                	je     0x18084ba9d
   18084ba6d:	8b ca                	mov    ecx,edx
   18084ba6f:	81 e1 ff 7f 00 00    	and    ecx,0x7fff
   18084ba75:	8b c1                	mov    eax,ecx
   18084ba77:	48 c1 e8 09          	shr    rax,0x9
   18084ba7b:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   18084ba7f:	4d 85 c9             	test   r9,r9
   18084ba82:	74 19                	je     0x18084ba9d
   18084ba84:	8b c1                	mov    eax,ecx
   18084ba86:	25 ff 01 00 00       	and    eax,0x1ff
   18084ba8b:	48 6b c8 70          	imul   rcx,rax,0x70
   18084ba8f:	49 03 c9             	add    rcx,r9
   18084ba92:	74 09                	je     0x18084ba9d
   18084ba94:	39 51 10             	cmp    DWORD PTR [rcx+0x10],edx
   18084ba97:	48 0f 45 cb          	cmovne rcx,rbx
   18084ba9b:	eb 03                	jmp    0x18084baa0
   18084ba9d:	48 8b cb             	mov    rcx,rbx
   18084baa0:	48 85 c9             	test   rcx,rcx
   18084baa3:	74 0a                	je     0x18084baaf
   18084baa5:	48 8b 09             	mov    rcx,QWORD PTR [rcx]
   18084baa8:	e8 c3 64 40 01       	call   0x181c51f70
   18084baad:	eb 0f                	jmp    0x18084babe
   18084baaf:	48 8b cb             	mov    rcx,rbx
   18084bab2:	e8 b9 64 40 01       	call   0x181c51f70
   18084bab7:	eb 05                	jmp    0x18084babe
   18084bab9:	b8 ff ff ff ff       	mov    eax,0xffffffff
   18084babe:	48 81 4c 24 50 00 00 	or     QWORD PTR [rsp+0x50],0xc0000
   18084bac5:	0c 00 
   18084bac7:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
   18084bacb:	4c 09 6c 24 58       	or     QWORD PTR [rsp+0x58],r13
   18084bad0:	48 8d 4d 90          	lea    rcx,[rbp-0x70]
   18084bad4:	f3 0f 11 75 94       	movss  DWORD PTR [rbp-0x6c],xmm6
   18084bad9:	89 44 24 68          	mov    DWORD PTR [rsp+0x68],eax
   18084badd:	89 5d 90             	mov    DWORD PTR [rbp-0x70],ebx
   18084bae0:	89 5d 98             	mov    DWORD PTR [rbp-0x68],ebx
   18084bae3:	e8 e8 22 d8 01       	call   0x1825cddd0
   18084bae8:	48 8b 8f 68 18 00 00 	mov    rcx,QWORD PTR [rdi+0x1868]
   18084baef:	48 8d 55 70          	lea    rdx,[rbp+0x70]
   18084baf3:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18084baf6:	ff 90 c8 02 00 00    	call   QWORD PTR [rax+0x2c8]
   18084bafc:	f3 0f 10 1d f0 0c 2d 	movss  xmm3,DWORD PTR [rip+0x22d0cf0]        # 0x182b1c7f4
   18084bb03:	02 
   18084bb04:	48 8d 55 7c          	lea    rdx,[rbp+0x7c]
   18084bb08:	f3 0f 10 55 a8       	movss  xmm2,DWORD PTR [rbp-0x58]
   18084bb0d:	f3 0f 10 4d a4       	movss  xmm1,DWORD PTR [rbp-0x5c]
   18084bb12:	f3 0f 10 45 a0       	movss  xmm0,DWORD PTR [rbp-0x60]
   18084bb17:	48 8b 8f 68 18 00 00 	mov    rcx,QWORD PTR [rdi+0x1868]
   18084bb1e:	f3 0f 59 d3          	mulss  xmm2,xmm3
   18084bb22:	f3 0f 59 cb          	mulss  xmm1,xmm3
   18084bb26:	f3 0f 58 50 08       	addss  xmm2,DWORD PTR [rax+0x8]
   18084bb2b:	f3 0f 59 c3          	mulss  xmm0,xmm3
   18084bb2f:	f3 0f 58 48 04       	addss  xmm1,DWORD PTR [rax+0x4]
   18084bb34:	f3 0f 58 00          	addss  xmm0,DWORD PTR [rax]
   18084bb38:	f3 0f 11 54 24 38    	movss  DWORD PTR [rsp+0x38],xmm2
   18084bb3e:	f3 0f 11 4c 24 34    	movss  DWORD PTR [rsp+0x34],xmm1
   18084bb44:	f3 0f 11 44 24 30    	movss  DWORD PTR [rsp+0x30],xmm0
   18084bb4a:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18084bb4d:	ff 90 c8 02 00 00    	call   QWORD PTR [rax+0x2c8]
   18084bb53:	48 8d 4d b0          	lea    rcx,[rbp-0x50]
   18084bb57:	48 8b d0             	mov    rdx,rax
   18084bb5a:	48 89 4c 24 20       	mov    QWORD PTR [rsp+0x20],rcx
   18084bb5f:	4c 8d 4c 24 40       	lea    r9,[rsp+0x40]
   18084bb64:	48 8b 0d a5 44 fc 02 	mov    rcx,QWORD PTR [rip+0x2fc44a5]        # 0x183810010
   18084bb6b:	4c 8d 44 24 30       	lea    r8,[rsp+0x30]
   18084bb70:	e8 6b da 9f ff       	call   0x1802495e0
   18084bb75:	f3 0f 10 45 5c       	movss  xmm0,DWORD PTR [rbp+0x5c]
   18084bb7a:	41 0f 2f c3          	comiss xmm0,xmm11
   18084bb7e:	76 08                	jbe    0x18084bb88
   18084bb80:	44 0f 28 d8          	movaps xmm11,xmm0
   18084bb84:	44 0f 28 e6          	movaps xmm12,xmm6
   18084bb88:	f3 41 0f 58 f5       	addss  xmm6,xmm13
   18084bb8d:	41 0f 2f f2          	comiss xmm6,xmm10
   18084bb91:	72 06                	jb     0x18084bb99
   18084bb93:	44 0f 2f ce          	comiss xmm9,xmm6
   18084bb97:	73 25                	jae    0x18084bbbe
   18084bb99:	0f 28 c6             	movaps xmm0,xmm6
   18084bb9c:	f3 41 0f 59 c6       	mulss  xmm0,xmm14
   18084bba1:	f3 41 0f 58 c7       	addss  xmm0,xmm15
   18084bba6:	e8 f1 03 09 02       	call   0x1828dbf9c
   18084bbab:	f3 41 0f 59 c0       	mulss  xmm0,xmm8
   18084bbb0:	f3 0f 5c f0          	subss  xmm6,xmm0
   18084bbb4:	f3 41 0f 5f f2       	maxss  xmm6,xmm10
   18084bbb9:	f3 41 0f 5d f1       	minss  xmm6,xmm9
   18084bbbe:	0f 2f fe             	comiss xmm7,xmm6
   18084bbc1:	76 05                	jbe    0x18084bbc8
   18084bbc3:	f3 41 0f 58 f0       	addss  xmm6,xmm8
   18084bbc8:	49 83 ee 01          	sub    r14,0x1
   18084bbcc:	0f 85 ae fd ff ff    	jne    0x18084b980
   18084bbd2:	44 0f 28 bc 24 90 01 	movaps xmm15,XMMWORD PTR [rsp+0x190]
   18084bbd9:	00 00 
   18084bbdb:	48 8d 15 0e d1 17 02 	lea    rdx,[rip+0x217d10e]        # 0x1829c8cf0
   18084bbe2:	44 0f 28 b4 24 a0 01 	movaps xmm14,XMMWORD PTR [rsp+0x1a0]
   18084bbe9:	00 00 
   18084bbeb:	0f 28 c7             	movaps xmm0,xmm7
   18084bbee:	44 0f 28 ac 24 b0 01 	movaps xmm13,XMMWORD PTR [rsp+0x1b0]
   18084bbf5:	00 00 
   18084bbf7:	48 8b cf             	mov    rcx,rdi
   18084bbfa:	44 0f 28 94 24 e0 01 	movaps xmm10,XMMWORD PTR [rsp+0x1e0]
   18084bc01:	00 00 
   18084bc03:	44 0f 28 8c 24 f0 01 	movaps xmm9,XMMWORD PTR [rsp+0x1f0]
   18084bc0a:	00 00 
   18084bc0c:	44 0f 28 84 24 00 02 	movaps xmm8,XMMWORD PTR [rsp+0x200]
   18084bc13:	00 00 
   18084bc15:	41 0f 14 c4          	unpcklps xmm0,xmm12
   18084bc19:	f2 0f 11 87 a8 17 00 	movsd  QWORD PTR [rdi+0x17a8],xmm0
   18084bc20:	00 
   18084bc21:	f3 0f 11 bf b0 17 00 	movss  DWORD PTR [rdi+0x17b0],xmm7
   18084bc28:	00 
   18084bc29:	e8 b2 53 5e 00       	call   0x180e30fe0
   18084bc2e:	48 8b 87 20 03 00 00 	mov    rax,QWORD PTR [rdi+0x320]
   18084bc35:	48 8d 54 24 30       	lea    rdx,[rsp+0x30]
   18084bc3a:	48 8b cf             	mov    rcx,rdi
   18084bc3d:	f3 0f 10 88 74 0c 00 	movss  xmm1,DWORD PTR [rax+0xc74]
   18084bc44:	00 
   18084bc45:	f3 0f 11 4c 24 38    	movss  DWORD PTR [rsp+0x38],xmm1
   18084bc4b:	48 89 5c 24 30       	mov    QWORD PTR [rsp+0x30],rbx
   18084bc50:	e8 7b 55 5e 00       	call   0x180e311d0
   18084bc55:	f3 0f 10 0d f7 b6 18 	movss  xmm1,DWORD PTR [rip+0x218b6f7]        # 0x1829d7354
   18084bc5c:	02 
   18084bc5d:	0f 28 c7             	movaps xmm0,xmm7
   18084bc60:	ff 15 ca 75 15 02    	call   QWORD PTR [rip+0x21575ca]        # 0x1829a3230
   18084bc66:	f3 0f 10 0d ae b6 18 	movss  xmm1,DWORD PTR [rip+0x218b6ae]        # 0x1829d731c
   18084bc6d:	02 
   18084bc6e:	f3 0f 10 3d ae b6 18 	movss  xmm7,DWORD PTR [rip+0x218b6ae]        # 0x1829d7324
   18084bc75:	02 
   18084bc76:	44 0f 28 a4 24 c0 01 	movaps xmm12,XMMWORD PTR [rsp+0x1c0]
   18084bc7d:	00 00 
   18084bc7f:	41 0f 2f cb          	comiss xmm1,xmm11
   18084bc83:	44 0f 28 9c 24 d0 01 	movaps xmm11,XMMWORD PTR [rsp+0x1d0]
   18084bc8a:	00 00 
   18084bc8c:	77 55                	ja     0x18084bce3

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018084bc8e <.text+0x84ac8e>:
   18084bc8e:	0f 2f f8             	comiss xmm7,xmm0
   18084bc91:	77 50                	ja     0x18084bce3
   18084bc93:	48 8b 87 30 17 00 00 	mov    rax,QWORD PTR [rdi+0x1730]
   18084bc9a:	48 b9 ef f9 ff ff ff 	movabs rcx,0xfffefffffffff9ef
   18084bca1:	ff fe ff 
   18084bca4:	48 23 c1             	and    rax,rcx
   18084bca7:	48 c7 87 24 17 00 00 	mov    QWORD PTR [rdi+0x1724],0x3f800000
   18084bcae:	00 00 80 3f 
   18084bcb2:	48 b9 08 00 00 00 00 	movabs rcx,0x100000000008
   18084bcb9:	10 00 00 
   18084bcbc:	48 0b c1             	or     rax,rcx
   18084bcbf:	48 8d 8d 80 01 00 00 	lea    rcx,[rbp+0x180]
   18084bcc6:	48 89 87 30 17 00 00 	mov    QWORD PTR [rdi+0x1730],rax
   18084bccd:	48 8b 57 10          	mov    rdx,QWORD PTR [rdi+0x10]
   18084bcd1:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   18084bcd4:	e8 47 26 1c 00       	call   0x180a0e320
   18084bcd9:	f3 0f 10 85 80 01 00 	movss  xmm0,DWORD PTR [rbp+0x180]
   18084bce0:	00 
   18084bce1:	eb 43                	jmp    0x18084bd26
   18084bce3:	48 b8 00 00 00 00 00 	movabs rax,0x1000000000000
   18084bcea:	00 01 00 
   18084bced:	48 8d 8d 80 01 00 00 	lea    rcx,[rbp+0x180]
   18084bcf4:	48 09 87 38 17 00 00 	or     QWORD PTR [rdi+0x1738],rax
   18084bcfb:	48 8b 57 10          	mov    rdx,QWORD PTR [rdi+0x10]
   18084bcff:	48 8b 87 20 03 00 00 	mov    rax,QWORD PTR [rdi+0x320]
   18084bd06:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   18084bd09:	f3 0f 10 b0 78 0c 00 	movss  xmm6,DWORD PTR [rax+0xc78]
   18084bd10:	00 
   18084bd11:	e8 0a 26 1c 00       	call   0x180a0e320
   18084bd16:	f3 0f 10 85 80 01 00 	movss  xmm0,DWORD PTR [rbp+0x180]
   18084bd1d:	00 
   18084bd1e:	f3 0f 5c c6          	subss  xmm0,xmm6
   18084bd22:	f3 0f 58 c7          	addss  xmm0,xmm7
   18084bd26:	f3 0f 11 87 74 17 00 	movss  DWORD PTR [rdi+0x1774],xmm0
   18084bd2d:	00 
   18084bd2e:	48 8d 8d 78 01 00 00 	lea    rcx,[rbp+0x178]
   18084bd35:	48 8b 57 10          	mov    rdx,QWORD PTR [rdi+0x10]
   18084bd39:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   18084bd3c:	e8 df 25 1c 00       	call   0x180a0e320
   18084bd41:	f3 0f 10 85 78 01 00 	movss  xmm0,DWORD PTR [rbp+0x178]
   18084bd48:	00 
   18084bd49:	4c 8d bf 98 17 00 00 	lea    r15,[rdi+0x1798]
   18084bd50:	8b b7 90 17 00 00    	mov    esi,DWORD PTR [rdi+0x1790]
   18084bd56:	0f 28 bc 24 10 02 00 	movaps xmm7,XMMWORD PTR [rsp+0x210]
   18084bd5d:	00 
   18084bd5e:	0f 28 b4 24 20 02 00 	movaps xmm6,XMMWORD PTR [rsp+0x220]
   18084bd65:	00 
   18084bd66:	f3 0f 11 85 80 01 00 	movss  DWORD PTR [rbp+0x180],xmm0
   18084bd6d:	00 
   18084bd6e:	85 f6                	test   esi,esi
   18084bd70:	7e 5b                	jle    0x18084bdcd

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018084bd72 <.text+0x84ad72>:
   18084bd72:	44 8b f6             	mov    r14d,esi
   18084bd75:	66 66 66 0f 1f 84 00 	data16 data16 nop WORD PTR [rax+rax*1+0x0]
   18084bd7c:	00 00 00 00 
   18084bd80:	4d 8b 27             	mov    r12,QWORD PTR [r15]
   18084bd83:	48 8d 8d 80 01 00 00 	lea    rcx,[rbp+0x180]
   18084bd8a:	4c 63 eb             	movsxd r13,ebx
   18084bd8d:	41 8b f6             	mov    esi,r14d
   18084bd90:	43 8b 14 ac          	mov    edx,DWORD PTR [r12+r13*4]
   18084bd94:	e8 77 bd f8 ff       	call   0x1807d7b10
   18084bd99:	84 c0                	test   al,al
   18084bd9b:	74 27                	je     0x18084bdc4
   18084bd9d:	45 85 f6             	test   r14d,r14d
   18084bda0:	7e 20                	jle    0x18084bdc2
   18084bda2:	41 8d 46 ff          	lea    eax,[r14-0x1]
   18084bda6:	3b d8                	cmp    ebx,eax
   18084bda8:	74 0c                	je     0x18084bdb6
   18084bdaa:	49 63 c6             	movsxd rax,r14d
   18084bdad:	41 8b 4c 84 fc       	mov    ecx,DWORD PTR [r12+rax*4-0x4]
   18084bdb2:	43 89 0c ac          	mov    DWORD PTR [r12+r13*4],ecx
   18084bdb6:	ff 8f 90 17 00 00    	dec    DWORD PTR [rdi+0x1790]
   18084bdbc:	8b b7 90 17 00 00    	mov    esi,DWORD PTR [rdi+0x1790]
   18084bdc2:	ff cb                	dec    ebx
   18084bdc4:	ff c3                	inc    ebx
   18084bdc6:	44 8b f6             	mov    r14d,esi
   18084bdc9:	3b de                	cmp    ebx,esi
   18084bdcb:	7c b3                	jl     0x18084bd80
   18084bdcd:	4c 8b ac 24 40 02 00 	mov    r13,QWORD PTR [rsp+0x240]
   18084bdd4:	00 
   18084bdd5:	4c 8b a4 24 48 02 00 	mov    r12,QWORD PTR [rsp+0x248]
   18084bddc:	00 
   18084bddd:	3b b7 a0 17 00 00    	cmp    esi,DWORD PTR [rdi+0x17a0]
   18084bde3:	0f 85 b5 00 00 00    	jne    0x18084be9e

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018084bde9 <.text+0x84ade9>:
   18084bde9:	41 f7 47 0c 00 00 00 	test   DWORD PTR [r15+0xc],0x40000000
   18084bdf0:	40 
   18084bdf1:	0f 85 a7 00 00 00    	jne    0x18084be9e
   18084bdf7:	41 8b 4f 08          	mov    ecx,DWORD PTR [r15+0x8]
   18084bdfb:	81 f9 fe ff ff 7f    	cmp    ecx,0x7ffffffe
   18084be01:	7e 0b                	jle    0x18084be0e
   18084be03:	ba 01 00 00 00       	mov    edx,0x1
   18084be08:	ff 15 22 75 15 02    	call   QWORD PTR [rip+0x2157522]        # 0x1829a3330
   18084be0e:	41 8b 4f 08          	mov    ecx,DWORD PTR [r15+0x8]
   18084be12:	41 b9 04 00 00 00    	mov    r9d,0x4
   18084be18:	41 8b 57 0c          	mov    edx,DWORD PTR [r15+0xc]
   18084be1c:	81 e2 ff ff ff 3f    	and    edx,0x3fffffff
   18084be22:	44 8d 71 01          	lea    r14d,[rcx+0x1]
   18084be26:	45 8b c6             	mov    r8d,r14d
   18084be29:	ff 15 11 75 15 02    	call   QWORD PTR [rip+0x2157511]        # 0x1829a3340
   18084be2f:	8b d8                	mov    ebx,eax
   18084be31:	41 3b c6             	cmp    eax,r14d
   18084be34:	7d 2a                	jge    0x18084be60
   18084be36:	85 c0                	test   eax,eax
   18084be38:	75 16                	jne    0x18084be50
   18084be3a:	41 83 fe ff          	cmp    r14d,0xffffffff
   18084be3e:	7f 10                	jg     0x18084be50
   18084be40:	bb ff ff ff ff       	mov    ebx,0xffffffff
   18084be45:	eb 19                	jmp    0x18084be60
   18084be47:	66 0f 1f 84 00 00 00 	nop    WORD PTR [rax+rax*1+0x0]
   18084be4e:	00 00 
   18084be50:	42 8d 04 33          	lea    eax,[rbx+r14*1]
   18084be54:	99                   	cdq
   18084be55:	2b c2                	sub    eax,edx
   18084be57:	d1 f8                	sar    eax,1
   18084be59:	8b d8                	mov    ebx,eax
   18084be5b:	41 3b c6             	cmp    eax,r14d
   18084be5e:	7c f0                	jl     0x18084be50
   18084be60:	4d 63 4f 08          	movsxd r9,DWORD PTR [r15+0x8]
   18084be64:	49 8b 0f             	mov    rcx,QWORD PTR [r15]
   18084be67:	49 c1 e1 02          	shl    r9,0x2
   18084be6b:	41 f7 47 0c 00 00 00 	test   DWORD PTR [r15+0xc],0xc0000000
   18084be72:	c0 
   18084be73:	4c 63 c3             	movsxd r8,ebx
   18084be76:	0f 94 c2             	sete   dl
   18084be79:	49 c1 e0 02          	shl    r8,0x2
   18084be7d:	ff 15 b5 74 15 02    	call   QWORD PTR [rip+0x21574b5]        # 0x1829a3338
   18084be83:	49 89 07             	mov    QWORD PTR [r15],rax
   18084be86:	41 8b 47 0c          	mov    eax,DWORD PTR [r15+0xc]
   18084be8a:	a9 00 00 00 c0       	test   eax,0xc0000000
   18084be8f:	74 09                	je     0x18084be9a
   18084be91:	25 ff ff ff 3f       	and    eax,0x3fffffff
   18084be96:	41 89 47 0c          	mov    DWORD PTR [r15+0xc],eax
   18084be9a:	41 89 5f 08          	mov    DWORD PTR [r15+0x8],ebx
   18084be9e:	ff 87 90 17 00 00    	inc    DWORD PTR [rdi+0x1790]
   18084bea4:	48 8b 87 98 17 00 00 	mov    rax,QWORD PTR [rdi+0x1798]
   18084beab:	f3 0f 10 85 78 01 00 	movss  xmm0,DWORD PTR [rbp+0x178]
   18084beb2:	00 
   18084beb3:	4c 8b bc 24 30 02 00 	mov    r15,QWORD PTR [rsp+0x230]
   18084beba:	00 
   18084bebb:	4c 8b b4 24 38 02 00 	mov    r14,QWORD PTR [rsp+0x238]
   18084bec2:	00 
   18084bec3:	48 8b 9c 24 70 02 00 	mov    rbx,QWORD PTR [rsp+0x270]
   18084beca:	00 
   18084becb:	48 63 ce             	movsxd rcx,esi
   18084bece:	48 8b b4 24 50 02 00 	mov    rsi,QWORD PTR [rsp+0x250]
   18084bed5:	00 
   18084bed6:	f3 0f 11 04 88       	movss  DWORD PTR [rax+rcx*4],xmm0

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018084bedb <.text+0x84aedb>:
   18084bedb:	48 81 c4 58 02 00 00 	add    rsp,0x258
   18084bee2:	5f                   	pop    rdi
   18084bee3:	5d                   	pop    rbp
   18084bee4:	c3                   	ret
