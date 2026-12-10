
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001808218b0 <.text+0x8208b0>:
   1808218b0:	48 89 5c 24 10       	mov    QWORD PTR [rsp+0x10],rbx
   1808218b5:	48 89 6c 24 18       	mov    QWORD PTR [rsp+0x18],rbp
   1808218ba:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   1808218bf:	41 56                	push   r14
   1808218c1:	48 83 ec 60          	sub    rsp,0x60
   1808218c5:	48 8b fa             	mov    rdi,rdx
   1808218c8:	45 33 f6             	xor    r14d,r14d
   1808218cb:	8b 51 08             	mov    edx,DWORD PTR [rcx+0x8]
   1808218ce:	49 8b d8             	mov    rbx,r8
   1808218d1:	48 8b e9             	mov    rbp,rcx
   1808218d4:	83 fa ff             	cmp    edx,0xffffffff
   1808218d7:	74 4c                	je     0x180821925
   1808218d9:	4c 8b 05 70 a6 1a 03 	mov    r8,QWORD PTR [rip+0x31aa670]        # 0x1839cbf50
   1808218e0:	4d 85 c0             	test   r8,r8
   1808218e3:	74 40                	je     0x180821925
   1808218e5:	83 fa fe             	cmp    edx,0xfffffffe
   1808218e8:	74 2e                	je     0x180821918
   1808218ea:	8b c2                	mov    eax,edx
   1808218ec:	25 ff 7f 00 00       	and    eax,0x7fff
   1808218f1:	8b c8                	mov    ecx,eax
   1808218f3:	48 c1 e8 09          	shr    rax,0x9
   1808218f7:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   1808218fb:	4d 85 c9             	test   r9,r9
   1808218fe:	74 18                	je     0x180821918
   180821900:	81 e1 ff 01 00 00    	and    ecx,0x1ff
   180821906:	48 6b c1 70          	imul   rax,rcx,0x70
   18082190a:	49 03 c1             	add    rax,r9
   18082190d:	74 09                	je     0x180821918
   18082190f:	39 50 10             	cmp    DWORD PTR [rax+0x10],edx
   180821912:	49 0f 45 c6          	cmovne rax,r14
   180821916:	eb 03                	jmp    0x18082191b
   180821918:	49 8b c6             	mov    rax,r14
   18082191b:	48 85 c0             	test   rax,rax
   18082191e:	74 05                	je     0x180821925
   180821920:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   180821923:	eb 03                	jmp    0x180821928
   180821925:	49 8b ce             	mov    rcx,r14
   180821928:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18082192b:	f3 0f 10 0b          	movss  xmm1,DWORD PTR [rbx]
   18082192f:	ff 90 68 10 00 00    	call   QWORD PTR [rax+0x1068]
   180821935:	84 c0                	test   al,al
   180821937:	0f 85 92 01 00 00    	jne    0x180821acf
   18082193d:	48 8b 4b 30          	mov    rcx,QWORD PTR [rbx+0x30]
   180821941:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180821944:	ff 10                	call   QWORD PTR [rax]
   180821946:	84 c0                	test   al,al
   180821948:	74 52                	je     0x18082199c
   18082194a:	48 8b 4b 30          	mov    rcx,QWORD PTR [rbx+0x30]
   18082194e:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180821951:	ff 50 08             	call   QWORD PTR [rax+0x8]
   180821954:	8b 50 10             	mov    edx,DWORD PTR [rax+0x10]
   180821957:	85 d2                	test   edx,edx
   180821959:	74 35                	je     0x180821990
   18082195b:	83 ea 01             	sub    edx,0x1
   18082195e:	74 22                	je     0x180821982
   180821960:	83 fa 02             	cmp    edx,0x2
   180821963:	74 0f                	je     0x180821974
   180821965:	c7 07 fb ff ff ff    	mov    DWORD PTR [rdi],0xfffffffb
   18082196b:	4c 89 77 04          	mov    QWORD PTR [rdi+0x4],r14
   18082196f:	e9 62 01 00 00       	jmp    0x180821ad6
   180821974:	48 8b 53 30          	mov    rdx,QWORD PTR [rbx+0x30]
   180821978:	48 8b cd             	mov    rcx,rbp
   18082197b:	e8 70 01 00 00       	call   0x180821af0
   180821980:	eb 1a                	jmp    0x18082199c
   180821982:	48 8b 53 30          	mov    rdx,QWORD PTR [rbx+0x30]
   180821986:	48 8b cd             	mov    rcx,rbp
   180821989:	e8 72 05 00 00       	call   0x180821f00
   18082198e:	eb 0c                	jmp    0x18082199c
   180821990:	48 8b 53 30          	mov    rdx,QWORD PTR [rbx+0x30]
   180821994:	48 8b cd             	mov    rcx,rbp
   180821997:	e8 e4 02 00 00       	call   0x180821c80
   18082199c:	8b 4d 08             	mov    ecx,DWORD PTR [rbp+0x8]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082199f <.text+0x82099f>:
   18082199f:	48 89 74 24 70       	mov    QWORD PTR [rsp+0x70],rsi
   1808219a4:	0f 29 7c 24 40       	movaps XMMWORD PTR [rsp+0x40],xmm7
   1808219a9:	f3 0f 10 3b          	movss  xmm7,DWORD PTR [rbx]
   1808219ad:	83 f9 ff             	cmp    ecx,0xffffffff
   1808219b0:	74 4c                	je     0x1808219fe
   1808219b2:	4c 8b 05 97 a5 1a 03 	mov    r8,QWORD PTR [rip+0x31aa597]        # 0x1839cbf50
   1808219b9:	4d 85 c0             	test   r8,r8
   1808219bc:	74 40                	je     0x1808219fe
   1808219be:	83 f9 fe             	cmp    ecx,0xfffffffe
   1808219c1:	74 2e                	je     0x1808219f1
   1808219c3:	8b c1                	mov    eax,ecx
   1808219c5:	25 ff 7f 00 00       	and    eax,0x7fff
   1808219ca:	8b d0                	mov    edx,eax
   1808219cc:	48 c1 e8 09          	shr    rax,0x9
   1808219d0:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   1808219d4:	4d 85 c9             	test   r9,r9
   1808219d7:	74 18                	je     0x1808219f1
   1808219d9:	81 e2 ff 01 00 00    	and    edx,0x1ff
   1808219df:	48 6b c2 70          	imul   rax,rdx,0x70
   1808219e3:	49 03 c1             	add    rax,r9
   1808219e6:	74 09                	je     0x1808219f1
   1808219e8:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   1808219eb:	49 0f 45 c6          	cmovne rax,r14
   1808219ef:	eb 03                	jmp    0x1808219f4
   1808219f1:	49 8b c6             	mov    rax,r14
   1808219f4:	48 85 c0             	test   rax,rax
   1808219f7:	74 05                	je     0x1808219fe
   1808219f9:	48 8b 30             	mov    rsi,QWORD PTR [rax]
   1808219fc:	eb 03                	jmp    0x180821a01
   1808219fe:	49 8b f6             	mov    rsi,r14
   180821a01:	48 8b 8e f8 0d 00 00 	mov    rcx,QWORD PTR [rsi+0xdf8]
   180821a08:	e8 c3 52 e0 ff       	call   0x180626cd0
   180821a0d:	84 c0                	test   al,al
   180821a0f:	0f 85 b0 00 00 00    	jne    0x180821ac5
   180821a15:	48 8b 8e f8 0d 00 00 	mov    rcx,QWORD PTR [rsi+0xdf8]
   180821a1c:	e8 4f f6 df ff       	call   0x180621070
   180821a21:	48 8b 8e f8 0d 00 00 	mov    rcx,QWORD PTR [rsi+0xdf8]
   180821a28:	8b d8                	mov    ebx,eax
   180821a2a:	e8 81 35 e0 ff       	call   0x180624fb0
   180821a2f:	83 fb ff             	cmp    ebx,0xffffffff
   180821a32:	0f 84 8d 00 00 00    	je     0x180821ac5
   180821a38:	3c 02                	cmp    al,0x2
   180821a3a:	0f 84 85 00 00 00    	je     0x180821ac5
   180821a40:	48 8b 8e f8 0d 00 00 	mov    rcx,QWORD PTR [rsi+0xdf8]
   180821a47:	48 8d 54 24 20       	lea    rdx,[rsp+0x20]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180821a4c <.text+0x820a4c>:
   180821a4c:	0f 29 74 24 50       	movaps XMMWORD PTR [rsp+0x50],xmm6
   180821a51:	e8 8a 35 e0 ff       	call   0x180624fe0
   180821a56:	48 8b d0             	mov    rdx,rax
   180821a59:	4c 8d 44 24 30       	lea    r8,[rsp+0x30]
   180821a5e:	48 8b ce             	mov    rcx,rsi
   180821a61:	e8 4a 70 ec ff       	call   0x1806e8ab0
   180821a66:	0f 28 f0             	movaps xmm6,xmm0
   180821a69:	0f 57 c9             	xorps  xmm1,xmm1
   180821a6c:	0f 2e f1             	ucomiss xmm6,xmm1
   180821a6f:	7a 02                	jp     0x180821a73
   180821a71:	74 4d                	je     0x180821ac0
   180821a73:	48 8b ce             	mov    rcx,rsi
   180821a76:	e8 a5 af 5f 00       	call   0x180e1ca20
   180821a7b:	f3 0f 59 3d 51 59 1b 	mulss  xmm7,DWORD PTR [rip+0x21b5951]        # 0x1829d73d4
   180821a82:	02 
   180821a83:	f2 0f 10 18          	movsd  xmm3,QWORD PTR [rax]
   180821a87:	8b 58 08             	mov    ebx,DWORD PTR [rax+0x8]
   180821a8a:	0f 28 cb             	movaps xmm1,xmm3
   180821a8d:	0f c6 c9 55          	shufps xmm1,xmm1,0x55
   180821a91:	0f 28 d7             	movaps xmm2,xmm7
   180821a94:	0f 28 c1             	movaps xmm0,xmm1
   180821a97:	f2 0f 11 5c 24 20    	movsd  QWORD PTR [rsp+0x20],xmm3
   180821a9d:	f3 0f 58 c6          	addss  xmm0,xmm6
   180821aa1:	e8 8a 6d da 01       	call   0x1825c8830
   180821aa6:	f2 0f 10 4c 24 20    	movsd  xmm1,QWORD PTR [rsp+0x20]
   180821aac:	0f c6 c9 e1          	shufps xmm1,xmm1,0xe1
   180821ab0:	f3 0f 10 c8          	movss  xmm1,xmm0
   180821ab4:	0f c6 c9 e1          	shufps xmm1,xmm1,0xe1
   180821ab8:	f2 0f 11 4d 14       	movsd  QWORD PTR [rbp+0x14],xmm1
   180821abd:	89 5d 1c             	mov    DWORD PTR [rbp+0x1c],ebx
   180821ac0:	0f 28 74 24 50       	movaps xmm6,XMMWORD PTR [rsp+0x50]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180821ac5 <.text+0x820ac5>:
   180821ac5:	48 8b 74 24 70       	mov    rsi,QWORD PTR [rsp+0x70]
   180821aca:	0f 28 7c 24 40       	movaps xmm7,XMMWORD PTR [rsp+0x40]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180821acf <.text+0x820acf>:
   180821acf:	4c 89 37             	mov    QWORD PTR [rdi],r14
   180821ad2:	44 89 77 08          	mov    DWORD PTR [rdi+0x8],r14d
   180821ad6:	4c 8d 5c 24 60       	lea    r11,[rsp+0x60]
   180821adb:	48 8b c7             	mov    rax,rdi
   180821ade:	49 8b 5b 18          	mov    rbx,QWORD PTR [r11+0x18]
   180821ae2:	49 8b 6b 20          	mov    rbp,QWORD PTR [r11+0x20]
   180821ae6:	49 8b 7b 28          	mov    rdi,QWORD PTR [r11+0x28]
   180821aea:	49 8b e3             	mov    rsp,r11
   180821aed:	41 5e                	pop    r14
   180821aef:	c3                   	ret
