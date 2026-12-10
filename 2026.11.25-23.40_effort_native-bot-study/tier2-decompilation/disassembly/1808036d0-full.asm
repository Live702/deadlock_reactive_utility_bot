
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001808036d0 <.text+0x8026d0>:
   1808036d0:	48 8b c4             	mov    rax,rsp
   1808036d3:	48 89 58 10          	mov    QWORD PTR [rax+0x10],rbx
   1808036d7:	48 89 70 18          	mov    QWORD PTR [rax+0x18],rsi
   1808036db:	48 89 78 20          	mov    QWORD PTR [rax+0x20],rdi
   1808036df:	55                   	push   rbp
   1808036e0:	41 54                	push   r12
   1808036e2:	41 55                	push   r13
   1808036e4:	41 56                	push   r14
   1808036e6:	41 57                	push   r15
   1808036e8:	48 8d a8 68 fd ff ff 	lea    rbp,[rax-0x298]
   1808036ef:	48 81 ec 70 03 00 00 	sub    rsp,0x370
   1808036f6:	f2 41 0f 10 00       	movsd  xmm0,QWORD PTR [r8]
   1808036fb:	4c 8b f1             	mov    r14,rcx
   1808036fe:	80 bd c0 02 00 00 00 	cmp    BYTE PTR [rbp+0x2c0],0x0
   180803705:	41 bd 01 00 00 00    	mov    r13d,0x1
   18080370b:	0f 29 70 c8          	movaps XMMWORD PTR [rax-0x38],xmm6
   18080370f:	49 8b c9             	mov    rcx,r9
   180803712:	0f 29 78 b8          	movaps XMMWORD PTR [rax-0x48],xmm7
   180803716:	4d 8b e1             	mov    r12,r9
   180803719:	44 0f 29 40 a8       	movaps XMMWORD PTR [rax-0x58],xmm8
   18080371e:	4d 8b f8             	mov    r15,r8
   180803721:	44 0f 29 48 98       	movaps XMMWORD PTR [rax-0x68],xmm9
   180803726:	48 8b f2             	mov    rsi,rdx
   180803729:	44 0f 29 50 88       	movaps XMMWORD PTR [rax-0x78],xmm10
   18080372e:	44 0f 29 98 78 ff ff 	movaps XMMWORD PTR [rax-0x88],xmm11
   180803735:	ff 
   180803736:	44 0f 29 a0 68 ff ff 	movaps XMMWORD PTR [rax-0x98],xmm12
   18080373d:	ff 
   18080373e:	44 0f 29 a8 58 ff ff 	movaps XMMWORD PTR [rax-0xa8],xmm13
   180803745:	ff 
   180803746:	41 8b 40 08          	mov    eax,DWORD PTR [r8+0x8]
   18080374a:	f2 0f 11 02          	movsd  QWORD PTR [rdx],xmm0
   18080374e:	89 42 08             	mov    DWORD PTR [rdx+0x8],eax
   180803751:	b8 04 00 00 00       	mov    eax,0x4
   180803756:	44 0f 45 e8          	cmovne r13d,eax
   18080375a:	49 8b 01             	mov    rax,QWORD PTR [r9]
   18080375d:	ff 90 08 02 00 00    	call   QWORD PTR [rax+0x208]
   180803763:	49 8b 8e 98 4b 00 00 	mov    rcx,QWORD PTR [r14+0x4b98]
   18080376a:	f3 44 0f 10 49 4c    	movss  xmm9,DWORD PTR [rcx+0x4c]
   180803770:	83 f8 01             	cmp    eax,0x1
   180803773:	74 09                	je     0x18080377e
   180803775:	f3 44 0f 5e 0d 2e 60 	divss  xmm9,DWORD PTR [rip+0x22f602e]        # 0x182af97ac
   18080377c:	2f 02 
   18080377e:	49 8b ce             	mov    rcx,r14
   180803781:	e8 ea af fd ff       	call   0x1807de770
   180803786:	33 ff                	xor    edi,edi
   180803788:	84 c0                	test   al,al
   18080378a:	0f 85 c4 00 00 00    	jne    0x180803854
   180803790:	41 8b 86 90 49 00 00 	mov    eax,DWORD PTR [r14+0x4990]
   180803797:	48 8d 0d 82 f5 45 03 	lea    rcx,[rip+0x345f582]        # 0x183c62d20
   18080379e:	89 85 a0 02 00 00    	mov    DWORD PTR [rbp+0x2a0],eax
   1808037a4:	48 8d 1d 25 f5 45 03 	lea    rbx,[rip+0x345f525]        # 0x183c62cd0
   1808037ab:	49 8b 46 18          	mov    rax,QWORD PTR [r14+0x18]
   1808037af:	48 8d 95 a0 02 00 00 	lea    rdx,[rbp+0x2a0]
   1808037b6:	80 b8 48 03 00 00 02 	cmp    BYTE PTR [rax+0x348],0x2
   1808037bd:	48 0f 45 d9          	cmovne rbx,rcx
   1808037c1:	48 8b cb             	mov    rcx,rbx
   1808037c4:	e8 87 4c ff ff       	call   0x1807f8450
   1808037c9:	85 c0                	test   eax,eax
   1808037cb:	78 3f                	js     0x18080380c
   1808037cd:	3b 43 28             	cmp    eax,DWORD PTR [rbx+0x28]
   1808037d0:	7d 3a                	jge    0x18080380c
   1808037d2:	8b 4b 2c             	mov    ecx,DWORD PTR [rbx+0x2c]
   1808037d5:	81 e1 ff ff ff 7f    	and    ecx,0x7fffffff
   1808037db:	75 08                	jne    0x1808037e5
   1808037dd:	8b d7                	mov    edx,edi
   1808037df:	48 83 c3 30          	add    rbx,0x30
   1808037e3:	eb 08                	jmp    0x1808037ed
   1808037e5:	48 8b 53 30          	mov    rdx,QWORD PTR [rbx+0x30]
   1808037e9:	48 83 c3 30          	add    rbx,0x30
   1808037ed:	48 98                	cdqe
   1808037ef:	4c 8d 04 40          	lea    r8,[rax+rax*2]
   1808037f3:	42 83 7c 82 08 ff    	cmp    DWORD PTR [rdx+r8*4+0x8],0xffffffff
   1808037f9:	7c 11                	jl     0x18080380c
   1808037fb:	48 8b c7             	mov    rax,rdi
   1808037fe:	85 c9                	test   ecx,ecx
   180803800:	74 03                	je     0x180803805
   180803802:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   180803805:	42 38 7c 80 04       	cmp    BYTE PTR [rax+r8*4+0x4],dil
   18080380a:	75 48                	jne    0x180803854
   18080380c:	49 8b 44 24 10       	mov    rax,QWORD PTR [r12+0x10]
   180803811:	48 85 c0             	test   rax,rax
   180803814:	74 2d                	je     0x180803843
   180803816:	44 8b 40 10          	mov    r8d,DWORD PTR [rax+0x10]
   18080381a:	b9 ff 7f 00 00       	mov    ecx,0x7fff
   18080381f:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
   180803822:	41 8b d0             	mov    edx,r8d
   180803825:	83 e0 01             	and    eax,0x1
   180803828:	c1 ea 0f             	shr    edx,0xf
   18080382b:	2b d0                	sub    edx,eax
   18080382d:	41 8b c0             	mov    eax,r8d
   180803830:	25 ff 7f 00 00       	and    eax,0x7fff
   180803835:	c1 e2 0f             	shl    edx,0xf
   180803838:	41 83 f8 ff          	cmp    r8d,0xffffffff
   18080383c:	0f 45 c8             	cmovne ecx,eax
   18080383f:	0b d1                	or     edx,ecx
   180803841:	eb 05                	jmp    0x180803848
   180803843:	ba ff ff ff ff       	mov    edx,0xffffffff
   180803848:	49 8b ce             	mov    rcx,r14
   18080384b:	e8 20 68 01 00       	call   0x18081a070
   180803850:	84 c0                	test   al,al
   180803852:	74 0d                	je     0x180803861
   180803854:	49 8b 86 98 4b 00 00 	mov    rax,QWORD PTR [r14+0x4b98]
   18080385b:	f3 44 0f 59 48 5c    	mulss  xmm9,DWORD PTR [rax+0x5c]
   180803861:	49 8b 4e 18          	mov    rcx,QWORD PTR [r14+0x18]
   180803865:	e8 26 93 61 00       	call   0x180e1cb90
   18080386a:	49 8b 0c 24          	mov    rcx,QWORD PTR [r12]
   18080386e:	48 8d 54 24 40       	lea    rdx,[rsp+0x40]
   180803873:	45 33 c9             	xor    r9d,r9d
   180803876:	45 33 c0             	xor    r8d,r8d
   180803879:	48 8b f8             	mov    rdi,rax
   18080387c:	48 8b 99 10 06 00 00 	mov    rbx,QWORD PTR [rcx+0x610]
   180803883:	49 8b 4e 18          	mov    rcx,QWORD PTR [r14+0x18]
   180803887:	e8 f4 7e 37 00       	call   0x180b7b780
   18080388c:	41 b1 01             	mov    r9b,0x1
   18080388f:	48 8d 54 24 30       	lea    rdx,[rsp+0x30]
   180803894:	4c 8b c0             	mov    r8,rax
   180803897:	49 8b cc             	mov    rcx,r12
   18080389a:	ff d3                	call   rbx
   18080389c:	f3 0f 10 07          	movss  xmm0,DWORD PTR [rdi]
   1808038a0:	f3 0f 10 4f 04       	movss  xmm1,DWORD PTR [rdi+0x4]
   1808038a5:	f3 0f 5c 00          	subss  xmm0,DWORD PTR [rax]
   1808038a9:	f3 0f 5c 48 04       	subss  xmm1,DWORD PTR [rax+0x4]
   1808038ae:	49 8b 86 98 4b 00 00 	mov    rax,QWORD PTR [r14+0x4b98]
   1808038b5:	f3 0f 59 c0          	mulss  xmm0,xmm0
   1808038b9:	f3 0f 59 c9          	mulss  xmm1,xmm1
   1808038bd:	f3 0f 58 c8          	addss  xmm1,xmm0
   1808038c1:	f3 0f 51 c1          	sqrtss xmm0,xmm1
   1808038c5:	0f 2f 40 54          	comiss xmm0,DWORD PTR [rax+0x54]
   1808038c9:	76 06                	jbe    0x1808038d1
   1808038cb:	f3 44 0f 59 48 58    	mulss  xmm9,DWORD PTR [rax+0x58]
   1808038d1:	f3 44 0f 10 15 7a 3a 	movss  xmm10,DWORD PTR [rip+0x21d3a7a]        # 0x1829d7354
   1808038d8:	1d 02 
   1808038da:	33 db                	xor    ebx,ebx
   1808038dc:	f3 44 0f 10 1d 27 3b 	movss  xmm11,DWORD PTR [rip+0x21d3b27]        # 0x1829d740c
   1808038e3:	1d 02 
   1808038e5:	8b fb                	mov    edi,ebx
   1808038e7:	f3 44 0f 10 2d ec 32 	movss  xmm13,DWORD PTR [rip+0x23032ec]        # 0x182b06bdc
   1808038ee:	30 02 
   1808038f0:	0f 57 ff             	xorps  xmm7,xmm7
   1808038f3:	f3 44 0f 10 25 8c 3a 	movss  xmm12,DWORD PTR [rip+0x21d3a8c]        # 0x1829d7388
   1808038fa:	1d 02 
   1808038fc:	45 0f 28 c1          	movaps xmm8,xmm9
   180803900:	ba 01 00 00 00       	mov    edx,0x1
   180803905:	33 c9                	xor    ecx,ecx
   180803907:	ff 15 1b f9 19 02    	call   QWORD PTR [rip+0x219f91b]        # 0x1829a3228
   18080390d:	85 c0                	test   eax,eax
   18080390f:	74 06                	je     0x180803917
   180803911:	41 0f 28 f2          	movaps xmm6,xmm10
   180803915:	eb 04                	jmp    0x18080391b
   180803917:	41 0f 28 f3          	movaps xmm6,xmm11
   18080391b:	41 0f 28 c8          	movaps xmm1,xmm8
   18080391f:	0f 28 c7             	movaps xmm0,xmm7
   180803922:	ff 15 08 f9 19 02    	call   QWORD PTR [rip+0x219f908]        # 0x1829a3230
   180803928:	80 bd c0 02 00 00 00 	cmp    BYTE PTR [rbp+0x2c0],0x0
   18080392f:	f2 41 0f 10 0f       	movsd  xmm1,QWORD PTR [r15]
   180803934:	41 8b 47 08          	mov    eax,DWORD PTR [r15+0x8]
   180803938:	f2 0f 11 0e          	movsd  QWORD PTR [rsi],xmm1
   18080393c:	89 46 08             	mov    DWORD PTR [rsi+0x8],eax
   18080393f:	f3 0f 59 c6          	mulss  xmm0,xmm6
   180803943:	0f 28 c8             	movaps xmm1,xmm0
   180803946:	f3 0f 58 4e 04       	addss  xmm1,DWORD PTR [rsi+0x4]
   18080394b:	f3 0f 11 4e 04       	movss  DWORD PTR [rsi+0x4],xmm1
   180803950:	f3 0f 58 06          	addss  xmm0,DWORD PTR [rsi]
   180803954:	f3 0f 11 06          	movss  DWORD PTR [rsi],xmm0
   180803958:	0f 84 65 04 00 00    	je     0x180803dc3
   18080395e:	45 33 c9             	xor    r9d,r9d
   180803961:	48 8d 54 24 40       	lea    rdx,[rsp+0x40]
   180803966:	45 33 c0             	xor    r8d,r8d
   180803969:	48 8b ce             	mov    rcx,rsi
   18080396c:	e8 cf c2 dc 01       	call   0x1825cfc40
   180803971:	49 8b 4e 18          	mov    rcx,QWORD PTR [r14+0x18]
   180803975:	48 8d 95 f0 00 00 00 	lea    rdx,[rbp+0xf0]
   18080397c:	45 33 c9             	xor    r9d,r9d
   18080397f:	45 33 c0             	xor    r8d,r8d
   180803982:	e8 f9 7d 37 00       	call   0x180b7b780
   180803987:	48 8b 0d 7a f6 19 02 	mov    rcx,QWORD PTR [rip+0x219f67a]        # 0x1829a3008
   18080398e:	f3 0f 10 54 24 48    	movss  xmm2,DWORD PTR [rsp+0x48]
   180803994:	f3 0f 10 4c 24 44    	movss  xmm1,DWORD PTR [rsp+0x44]
   18080399a:	f3 0f 10 44 24 40    	movss  xmm0,DWORD PTR [rsp+0x40]
   1808039a0:	f3 0f 10 19          	movss  xmm3,DWORD PTR [rcx]
   1808039a4:	48 8d 8d 50 01 00 00 	lea    rcx,[rbp+0x150]
   1808039ab:	f3 0f 58 db          	addss  xmm3,xmm3
   1808039af:	f3 41 0f 59 dd       	mulss  xmm3,xmm13
   1808039b4:	f3 0f 59 d3          	mulss  xmm2,xmm3
   1808039b8:	f3 0f 59 cb          	mulss  xmm1,xmm3
   1808039bc:	f3 0f 58 50 08       	addss  xmm2,DWORD PTR [rax+0x8]
   1808039c1:	f3 0f 59 c3          	mulss  xmm0,xmm3
   1808039c5:	f3 0f 58 48 04       	addss  xmm1,DWORD PTR [rax+0x4]
   1808039ca:	f3 0f 58 00          	addss  xmm0,DWORD PTR [rax]
   1808039ce:	f3 0f 11 54 24 38    	movss  DWORD PTR [rsp+0x38],xmm2
   1808039d4:	f3 0f 11 4c 24 34    	movss  DWORD PTR [rsp+0x34],xmm1
   1808039da:	f3 0f 11 44 24 30    	movss  DWORD PTR [rsp+0x30],xmm0
   1808039e0:	e8 8b b9 a4 ff       	call   0x18024f370
   1808039e5:	48 8d 8d 20 01 00 00 	lea    rcx,[rbp+0x120]
   1808039ec:	48 89 9d 70 01 00 00 	mov    QWORD PTR [rbp+0x170],rbx
   1808039f3:	48 89 9d 78 01 00 00 	mov    QWORD PTR [rbp+0x178],rbx
   1808039fa:	48 89 9d 80 01 00 00 	mov    QWORD PTR [rbp+0x180],rbx
   180803a01:	c7 85 94 01 00 00 00 	mov    DWORD PTR [rbp+0x194],0x7000000
   180803a08:	00 00 07 
   180803a0b:	89 9d 88 01 00 00    	mov    DWORD PTR [rbp+0x188],ebx
   180803a11:	c7 85 8c 01 00 00 ff 	mov    DWORD PTR [rbp+0x18c],0xffffffff
   180803a18:	ff ff ff 
   180803a1b:	c7 85 90 01 00 00 00 	mov    DWORD PTR [rbp+0x190],0x0
   180803a22:	00 00 00 
   180803a25:	48 c7 85 d0 01 00 00 	mov    QWORD PTR [rbp+0x1d0],0xffffffffffffffff
   180803a2c:	ff ff ff ff 
   180803a30:	e8 7b 84 e0 01       	call   0x18260beb0
   180803a35:	49 8b 5e 18          	mov    rbx,QWORD PTR [r14+0x18]
   180803a39:	33 c0                	xor    eax,eax
   180803a3b:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
   180803a3f:	48 8b cb             	mov    rcx,rbx
   180803a42:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
   180803a46:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
   180803a49:	0f b6 45 d9          	movzx  eax,BYTE PTR [rbp-0x27]
   180803a4d:	24 c9                	and    al,0xc9
   180803a4f:	48 c7 45 c0 ff ff ff 	mov    QWORD PTR [rbp-0x40],0xffffffffffffffff
   180803a56:	ff 
   180803a57:	0c 49                	or     al,0x49
   180803a59:	48 c7 45 c8 ff ff ff 	mov    QWORD PTR [rbp-0x38],0xffffffffffffffff
   180803a60:	ff 
   180803a61:	88 45 d9             	mov    BYTE PTR [rbp-0x27],al
   180803a64:	48 8d 05 15 5a 1c 02 	lea    rax,[rip+0x21c5a15]        # 0x1829c9480
   180803a6b:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
   180803a6f:	c7 45 d4 ff ff 00 0f 	mov    DWORD PTR [rbp-0x2c],0xf00ffff
   180803a76:	c6 45 e0 00          	mov    BYTE PTR [rbp-0x20],0x0
   180803a7a:	c6 45 d8 03          	mov    BYTE PTR [rbp-0x28],0x3
   180803a7e:	48 c7 45 a8 03 10 1c 	mov    QWORD PTR [rbp-0x58],0x1c1003
   180803a85:	00 
   180803a86:	e8 e5 e4 44 01       	call   0x181c51f70
   180803a8b:	48 8b cb             	mov    rcx,rbx
   180803a8e:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
   180803a91:	e8 3a aa 45 01       	call   0x181c5e4d0
   180803a96:	66 89 45 d0          	mov    WORD PTR [rbp-0x30],ax
   180803a9a:	48 85 db             	test   rbx,rbx
   180803a9d:	0f 84 93 00 00 00    	je     0x180803b36
   180803aa3:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   180803aa6:	48 8b cb             	mov    rcx,rbx
   180803aa9:	ff 90 28 02 00 00    	call   QWORD PTR [rax+0x228]
   180803aaf:	48 85 c0             	test   rax,rax
   180803ab2:	74 12                	je     0x180803ac6
   180803ab4:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   180803ab7:	48 8b cb             	mov    rcx,rbx
   180803aba:	ff 90 28 02 00 00    	call   QWORD PTR [rax+0x228]
   180803ac0:	f6 40 5a 04          	test   BYTE PTR [rax+0x5a],0x4
   180803ac4:	75 70                	jne    0x180803b36
   180803ac6:	8b 93 ec 03 00 00    	mov    edx,DWORD PTR [rbx+0x3ec]
   180803acc:	83 fa ff             	cmp    edx,0xffffffff
   180803acf:	74 59                	je     0x180803b2a
   180803ad1:	4c 8b 05 78 84 1c 03 	mov    r8,QWORD PTR [rip+0x31c8478]        # 0x1839cbf50
   180803ad8:	4d 85 c0             	test   r8,r8
   180803adb:	74 4d                	je     0x180803b2a
   180803add:	83 fa fe             	cmp    edx,0xfffffffe
   180803ae0:	74 35                	je     0x180803b17
   180803ae2:	8b ca                	mov    ecx,edx
   180803ae4:	81 e1 ff 7f 00 00    	and    ecx,0x7fff
   180803aea:	8b c1                	mov    eax,ecx
   180803aec:	48 c1 e8 09          	shr    rax,0x9
   180803af0:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   180803af4:	4d 85 c9             	test   r9,r9
   180803af7:	74 1e                	je     0x180803b17
   180803af9:	8b c1                	mov    eax,ecx
   180803afb:	25 ff 01 00 00       	and    eax,0x1ff
   180803b00:	48 6b c8 70          	imul   rcx,rax,0x70
   180803b04:	49 03 c9             	add    rcx,r9
   180803b07:	74 0e                	je     0x180803b17
   180803b09:	39 51 10             	cmp    DWORD PTR [rcx+0x10],edx
   180803b0c:	b8 00 00 00 00       	mov    eax,0x0
   180803b11:	48 0f 45 c8          	cmovne rcx,rax
   180803b15:	eb 04                	jmp    0x180803b1b
   180803b17:	33 c0                	xor    eax,eax
   180803b19:	8b c8                	mov    ecx,eax
   180803b1b:	48 85 c9             	test   rcx,rcx
   180803b1e:	74 0c                	je     0x180803b2c
   180803b20:	48 8b 09             	mov    rcx,QWORD PTR [rcx]
   180803b23:	e8 48 e4 44 01       	call   0x181c51f70
   180803b28:	eb 11                	jmp    0x180803b3b
   180803b2a:	33 c0                	xor    eax,eax
   180803b2c:	48 8b c8             	mov    rcx,rax
   180803b2f:	e8 3c e4 44 01       	call   0x181c51f70
   180803b34:	eb 05                	jmp    0x180803b3b
   180803b36:	b8 ff ff ff ff       	mov    eax,0xffffffff
   180803b3b:	49 8b 4e 18          	mov    rcx,QWORD PTR [r14+0x18]
   180803b3f:	48 8d 95 fc 00 00 00 	lea    rdx,[rbp+0xfc]
   180803b46:	45 33 c9             	xor    r9d,r9d
   180803b49:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
   180803b4c:	45 33 c0             	xor    r8d,r8d
   180803b4f:	e8 2c 7c 37 00       	call   0x180b7b780
   180803b54:	8b 0d 5e 51 1c 02    	mov    ecx,DWORD PTR [rip+0x21c515e]        # 0x1829c8cb8
   180803b5a:	4c 8d 4c 24 30       	lea    r9,[rsp+0x30]
   180803b5f:	f2 0f 10 0d 49 51 1c 	movsd  xmm1,QWORD PTR [rip+0x21c5149]        # 0x1829c8cb0
   180803b66:	02 
   180803b67:	48 8d 55 00          	lea    rdx,[rbp+0x0]
   180803b6b:	89 4d f8             	mov    DWORD PTR [rbp-0x8],ecx
   180803b6e:	4c 8b c0             	mov    r8,rax
   180803b71:	48 8d 8d 20 01 00 00 	lea    rcx,[rbp+0x120]
   180803b78:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
   180803b7f:	0f 10 45 f0          	movups xmm0,XMMWORD PTR [rbp-0x10]
   180803b83:	48 89 4c 24 28       	mov    QWORD PTR [rsp+0x28],rcx
   180803b88:	48 8d 4d a0          	lea    rcx,[rbp-0x60]
   180803b8c:	48 89 4c 24 20       	mov    QWORD PTR [rsp+0x20],rcx
   180803b91:	48 8b 0d 78 c4 00 03 	mov    rcx,QWORD PTR [rip+0x300c478]        # 0x183810010
   180803b98:	f2 0f 10 c1          	movsd  xmm0,xmm1
   180803b9c:	0f 11 45 f0          	movups XMMWORD PTR [rbp-0x10],xmm0
   180803ba0:	c6 45 28 00          	mov    BYTE PTR [rbp+0x28],0x0
   180803ba4:	0f 11 45 00          	movups XMMWORD PTR [rbp+0x0],xmm0
   180803ba8:	e8 83 28 48 01       	call   0x181c86430
   180803bad:	48 8d 4d 60          	lea    rcx,[rbp+0x60]
   180803bb1:	e8 ba b7 a4 ff       	call   0x18024f370
   180803bb6:	33 c0                	xor    eax,eax
   180803bb8:	c7 85 a4 00 00 00 00 	mov    DWORD PTR [rbp+0xa4],0x7000000
   180803bbf:	00 00 07 
   180803bc2:	48 8d 4d 30          	lea    rcx,[rbp+0x30]
   180803bc6:	48 89 85 80 00 00 00 	mov    QWORD PTR [rbp+0x80],rax
   180803bcd:	48 89 85 88 00 00 00 	mov    QWORD PTR [rbp+0x88],rax
   180803bd4:	48 89 85 90 00 00 00 	mov    QWORD PTR [rbp+0x90],rax
   180803bdb:	89 85 98 00 00 00    	mov    DWORD PTR [rbp+0x98],eax
   180803be1:	89 85 a0 00 00 00    	mov    DWORD PTR [rbp+0xa0],eax
   180803be7:	c7 85 9c 00 00 00 ff 	mov    DWORD PTR [rbp+0x9c],0xffffffff
   180803bee:	ff ff ff 
   180803bf1:	48 c7 85 e0 00 00 00 	mov    QWORD PTR [rbp+0xe0],0xffffffffffffffff
   180803bf8:	ff ff ff ff 
   180803bfc:	e8 af 82 e0 01       	call   0x18260beb0
   180803c01:	0f b6 45 89          	movzx  eax,BYTE PTR [rbp-0x77]
   180803c05:	33 c9                	xor    ecx,ecx
   180803c07:	49 8b 5e 18          	mov    rbx,QWORD PTR [r14+0x18]
   180803c0b:	24 c9                	and    al,0xc9
   180803c0d:	0c 49                	or     al,0x49
   180803c0f:	48 89 4c 24 60       	mov    QWORD PTR [rsp+0x60],rcx
   180803c14:	88 45 89             	mov    BYTE PTR [rbp-0x77],al
   180803c17:	48 8d 05 62 58 1c 02 	lea    rax,[rip+0x21c5862]        # 0x1829c9480
   180803c1e:	48 89 4c 24 68       	mov    QWORD PTR [rsp+0x68],rcx
   180803c23:	89 4d 80             	mov    DWORD PTR [rbp-0x80],ecx
   180803c26:	88 4d 90             	mov    BYTE PTR [rbp-0x70],cl
   180803c29:	48 89 4c 24 58       	mov    QWORD PTR [rsp+0x58],rcx
   180803c2e:	48 8b cb             	mov    rcx,rbx
   180803c31:	48 89 44 24 50       	mov    QWORD PTR [rsp+0x50],rax
   180803c36:	48 c7 44 24 70 ff ff 	mov    QWORD PTR [rsp+0x70],0xffffffffffffffff
   180803c3d:	ff ff 
   180803c3f:	48 c7 44 24 78 ff ff 	mov    QWORD PTR [rsp+0x78],0xffffffffffffffff
   180803c46:	ff ff 
   180803c48:	c7 45 84 ff ff 00 0f 	mov    DWORD PTR [rbp-0x7c],0xf00ffff
   180803c4f:	c6 45 88 03          	mov    BYTE PTR [rbp-0x78],0x3
   180803c53:	e8 18 e3 44 01       	call   0x181c51f70
   180803c58:	48 8b cb             	mov    rcx,rbx
   180803c5b:	89 44 24 70          	mov    DWORD PTR [rsp+0x70],eax
   180803c5f:	e8 6c a8 45 01       	call   0x181c5e4d0
   180803c64:	66 89 45 80          	mov    WORD PTR [rbp-0x80],ax
   180803c68:	48 85 db             	test   rbx,rbx
   180803c6b:	0f 84 93 00 00 00    	je     0x180803d04
   180803c71:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   180803c74:	48 8b cb             	mov    rcx,rbx
   180803c77:	ff 90 28 02 00 00    	call   QWORD PTR [rax+0x228]
   180803c7d:	48 85 c0             	test   rax,rax
   180803c80:	74 12                	je     0x180803c94
   180803c82:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   180803c85:	48 8b cb             	mov    rcx,rbx
   180803c88:	ff 90 28 02 00 00    	call   QWORD PTR [rax+0x228]
   180803c8e:	f6 40 5a 04          	test   BYTE PTR [rax+0x5a],0x4
   180803c92:	75 70                	jne    0x180803d04
   180803c94:	8b 93 ec 03 00 00    	mov    edx,DWORD PTR [rbx+0x3ec]
   180803c9a:	83 fa ff             	cmp    edx,0xffffffff
   180803c9d:	74 59                	je     0x180803cf8
   180803c9f:	4c 8b 05 aa 82 1c 03 	mov    r8,QWORD PTR [rip+0x31c82aa]        # 0x1839cbf50
   180803ca6:	4d 85 c0             	test   r8,r8
   180803ca9:	74 4d                	je     0x180803cf8
   180803cab:	83 fa fe             	cmp    edx,0xfffffffe
   180803cae:	74 35                	je     0x180803ce5
   180803cb0:	8b ca                	mov    ecx,edx
   180803cb2:	81 e1 ff 7f 00 00    	and    ecx,0x7fff
   180803cb8:	8b c1                	mov    eax,ecx
   180803cba:	48 c1 e8 09          	shr    rax,0x9
   180803cbe:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   180803cc2:	4d 85 c9             	test   r9,r9
   180803cc5:	74 1e                	je     0x180803ce5
   180803cc7:	8b c1                	mov    eax,ecx
   180803cc9:	25 ff 01 00 00       	and    eax,0x1ff
   180803cce:	48 6b c8 70          	imul   rcx,rax,0x70
   180803cd2:	49 03 c9             	add    rcx,r9
   180803cd5:	74 0e                	je     0x180803ce5
   180803cd7:	39 51 10             	cmp    DWORD PTR [rcx+0x10],edx
   180803cda:	b8 00 00 00 00       	mov    eax,0x0
   180803cdf:	48 0f 45 c8          	cmovne rcx,rax
   180803ce3:	eb 04                	jmp    0x180803ce9
   180803ce5:	33 c0                	xor    eax,eax
   180803ce7:	8b c8                	mov    ecx,eax
   180803ce9:	48 85 c9             	test   rcx,rcx
   180803cec:	74 0c                	je     0x180803cfa
   180803cee:	48 8b 09             	mov    rcx,QWORD PTR [rcx]
   180803cf1:	e8 7a e2 44 01       	call   0x181c51f70
   180803cf6:	eb 11                	jmp    0x180803d09
   180803cf8:	33 c0                	xor    eax,eax
   180803cfa:	48 8b c8             	mov    rcx,rax
   180803cfd:	e8 6e e2 44 01       	call   0x181c51f70
   180803d02:	eb 05                	jmp    0x180803d09
   180803d04:	b8 ff ff ff ff       	mov    eax,0xffffffff
   180803d09:	89 44 24 78          	mov    DWORD PTR [rsp+0x78],eax
   180803d0d:	49 8b 46 18          	mov    rax,QWORD PTR [r14+0x18]
   180803d11:	0f b6 88 48 03 00 00 	movzx  ecx,BYTE PTR [rax+0x348]
   180803d18:	e8 43 ea 3b 00       	call   0x180bc2760
   180803d1d:	45 33 c9             	xor    r9d,r9d
   180803d20:	48 8d 95 08 01 00 00 	lea    rdx,[rbp+0x108]
   180803d27:	45 33 c0             	xor    r8d,r8d
   180803d2a:	48 8b 48 18          	mov    rcx,QWORD PTR [rax+0x18]
   180803d2e:	48 b8 00 00 00 00 08 	movabs rax,0x800000000
   180803d35:	00 00 00 
   180803d38:	48 83 c9 30          	or     rcx,0x30
   180803d3c:	48 c7 44 24 58 03 10 	mov    QWORD PTR [rsp+0x58],0x1c1003
   180803d43:	1c 00 
   180803d45:	48 89 4c 24 60       	mov    QWORD PTR [rsp+0x60],rcx
   180803d4a:	49 8b 4e 18          	mov    rcx,QWORD PTR [r14+0x18]
   180803d4e:	48 89 44 24 68       	mov    QWORD PTR [rsp+0x68],rax
   180803d53:	e8 28 7a 37 00       	call   0x180b7b780
   180803d58:	41 0f 28 cc          	movaps xmm1,xmm12
   180803d5c:	48 8d 8d e0 01 00 00 	lea    rcx,[rbp+0x1e0]
   180803d63:	48 8b d8             	mov    rbx,rax
   180803d66:	e8 a5 be a4 ff       	call   0x18024fc10
   180803d6b:	48 8b d0             	mov    rdx,rax
   180803d6e:	48 8d 4d 00          	lea    rcx,[rbp+0x0]
   180803d72:	e8 b9 ba a4 ff       	call   0x18024f830
   180803d77:	48 8b 0d 92 c2 00 03 	mov    rcx,QWORD PTR [rip+0x300c292]        # 0x183810010
   180803d7e:	48 8d 45 30          	lea    rax,[rbp+0x30]
   180803d82:	48 89 44 24 28       	mov    QWORD PTR [rsp+0x28],rax
   180803d87:	4c 8d 4c 24 30       	lea    r9,[rsp+0x30]
   180803d8c:	48 8d 44 24 50       	lea    rax,[rsp+0x50]
   180803d91:	4c 8b c3             	mov    r8,rbx
   180803d94:	48 8d 55 00          	lea    rdx,[rbp+0x0]
   180803d98:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180803d9d:	e8 8e 26 48 01       	call   0x181c86430
   180803da2:	4c 39 65 38          	cmp    QWORD PTR [rbp+0x38],r12
   180803da6:	75 26                	jne    0x180803dce
   180803da8:	49 8b 86 98 4b 00 00 	mov    rax,QWORD PTR [r14+0x4b98]
   180803daf:	41 0f 28 c1          	movaps xmm0,xmm9
   180803db3:	41 0f 28 f8          	movaps xmm7,xmm8
   180803db7:	33 db                	xor    ebx,ebx
   180803db9:	f3 0f 59 40 50       	mulss  xmm0,DWORD PTR [rax+0x50]
   180803dbe:	f3 44 0f 58 c0       	addss  xmm8,xmm0
   180803dc3:	ff c7                	inc    edi
   180803dc5:	41 3b fd             	cmp    edi,r13d
   180803dc8:	0f 8c 32 fb ff ff    	jl     0x180803900
   180803dce:	4c 8d 9c 24 70 03 00 	lea    r11,[rsp+0x370]
   180803dd5:	00 
   180803dd6:	48 8b c6             	mov    rax,rsi
   180803dd9:	49 8b 5b 38          	mov    rbx,QWORD PTR [r11+0x38]
   180803ddd:	49 8b 73 40          	mov    rsi,QWORD PTR [r11+0x40]
   180803de1:	49 8b 7b 48          	mov    rdi,QWORD PTR [r11+0x48]
   180803de5:	41 0f 28 73 f0       	movaps xmm6,XMMWORD PTR [r11-0x10]
   180803dea:	41 0f 28 7b e0       	movaps xmm7,XMMWORD PTR [r11-0x20]
   180803def:	45 0f 28 43 d0       	movaps xmm8,XMMWORD PTR [r11-0x30]
   180803df4:	45 0f 28 4b c0       	movaps xmm9,XMMWORD PTR [r11-0x40]
   180803df9:	45 0f 28 53 b0       	movaps xmm10,XMMWORD PTR [r11-0x50]
   180803dfe:	45 0f 28 5b a0       	movaps xmm11,XMMWORD PTR [r11-0x60]
   180803e03:	45 0f 28 63 90       	movaps xmm12,XMMWORD PTR [r11-0x70]
   180803e08:	45 0f 28 6b 80       	movaps xmm13,XMMWORD PTR [r11-0x80]
   180803e0d:	49 8b e3             	mov    rsp,r11
   180803e10:	41 5f                	pop    r15
   180803e12:	41 5e                	pop    r14
   180803e14:	41 5d                	pop    r13
   180803e16:	41 5c                	pop    r12
   180803e18:	5d                   	pop    rbp
   180803e19:	c3                   	ret
