
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d30690 <.text+0xd2f690>:
   180d30690:	48 0f ba e2 16       	bt     rdx,0x16
   180d30695:	0f 83 a3 07 00 00    	jae    0x180d30e3e
   180d3069b:	48 8b c4             	mov    rax,rsp
   180d3069e:	55                   	push   rbp
   180d3069f:	41 55                	push   r13
   180d306a1:	48 8d a8 98 fd ff ff 	lea    rbp,[rax-0x268]
   180d306a8:	48 81 ec 58 03 00 00 	sub    rsp,0x358

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d306af <.text+0xd2f6af>:
   180d306af:	48 89 58 08          	mov    QWORD PTR [rax+0x8],rbx
   180d306b3:	4c 8b e9             	mov    r13,rcx
   180d306b6:	48 89 70 18          	mov    QWORD PTR [rax+0x18],rsi
   180d306ba:	48 89 78 20          	mov    QWORD PTR [rax+0x20],rdi
   180d306be:	4c 89 60 e8          	mov    QWORD PTR [rax-0x18],r12
   180d306c2:	4c 89 70 e0          	mov    QWORD PTR [rax-0x20],r14
   180d306c6:	4c 89 78 d8          	mov    QWORD PTR [rax-0x28],r15
   180d306ca:	44 0f 29 48 98       	movaps XMMWORD PTR [rax-0x68],xmm9
   180d306cf:	44 0f 29 50 88       	movaps XMMWORD PTR [rax-0x78],xmm10
   180d306d4:	44 0f 29 98 78 ff ff 	movaps XMMWORD PTR [rax-0x88],xmm11
   180d306db:	ff 
   180d306dc:	44 0f 29 a0 68 ff ff 	movaps XMMWORD PTR [rax-0x98],xmm12
   180d306e3:	ff 
   180d306e4:	44 0f 29 a8 58 ff ff 	movaps XMMWORD PTR [rax-0xa8],xmm13
   180d306eb:	ff 
   180d306ec:	44 0f 29 b0 48 ff ff 	movaps XMMWORD PTR [rax-0xb8],xmm14
   180d306f3:	ff 
   180d306f4:	e8 a7 42 8f ff       	call   0x1806249a0
   180d306f9:	48 8b d0             	mov    rdx,rax
   180d306fc:	48 8d 8d 78 02 00 00 	lea    rcx,[rbp+0x278]
   180d30703:	e8 18 ea 8e ff       	call   0x18061f120
   180d30708:	48 8d 55 10          	lea    rdx,[rbp+0x10]
   180d3070c:	48 8d 8d 78 02 00 00 	lea    rcx,[rbp+0x278]
   180d30713:	e8 78 d3 8f ff       	call   0x18062da90
   180d30718:	4c 8b 45 18          	mov    r8,QWORD PTR [rbp+0x18]
   180d3071c:	45 0f 57 c9          	xorps  xmm9,xmm9
   180d30720:	8b 45 10             	mov    eax,DWORD PTR [rbp+0x10]
   180d30723:	44 8b 25 d6 b4 87 03 	mov    r12d,DWORD PTR [rip+0x387b4d6]        # 0x1845abc00
   180d3072a:	f3 44 0f 10 15 fd 6b 	movss  xmm10,DWORD PTR [rip+0x1ca6bfd]        # 0x1829d7330
   180d30731:	ca 01 
   180d30733:	f3 44 0f 10 25 88 c0 	movss  xmm12,DWORD PTR [rip+0x1dec088]        # 0x182b1c7c4
   180d3073a:	de 01 
   180d3073c:	f3 44 0f 10 1d 7f 6c 	movss  xmm11,DWORD PTR [rip+0x1ca6c7f]        # 0x1829d73c4
   180d30743:	ca 01 
   180d30745:	f3 44 0f 10 35 3a 6c 	movss  xmm14,DWORD PTR [rip+0x1ca6c3a]        # 0x1829d7388
   180d3074c:	ca 01 
   180d3074e:	f3 44 0f 10 2d 19 6c 	movss  xmm13,DWORD PTR [rip+0x1ca6c19]        # 0x1829d7370
   180d30755:	ca 01 
   180d30757:	0f 29 b4 24 30 03 00 	movaps XMMWORD PTR [rsp+0x330],xmm6
   180d3075e:	00 
   180d3075f:	0f 29 bc 24 20 03 00 	movaps XMMWORD PTR [rsp+0x320],xmm7
   180d30766:	00 
   180d30767:	4c 89 45 98          	mov    QWORD PTR [rbp-0x68],r8
   180d3076b:	89 45 90             	mov    DWORD PTR [rbp-0x70],eax
   180d3076e:	44 0f 29 84 24 10 03 	movaps XMMWORD PTR [rsp+0x310],xmm8
   180d30775:	00 00 
   180d30777:	65 48 8b 04 25 58 00 	mov    rax,QWORD PTR gs:0x58
   180d3077e:	00 00 
   180d30780:	4c 8d 35 59 37 ef 01 	lea    r14,[rip+0x1ef3759]        # 0x182c23ee0
   180d30787:	45 33 ff             	xor    r15d,r15d
   180d3078a:	b9 48 4b 00 00       	mov    ecx,0x4b48
   180d3078f:	83 7d 90 ff          	cmp    DWORD PTR [rbp-0x70],0xffffffff
   180d30793:	48 8d 35 66 37 ef 01 	lea    rsi,[rip+0x1ef3766]        # 0x182c23f00
   180d3079a:	48 8d 1d 4f 1f 05 03 	lea    rbx,[rip+0x3051f4f]        # 0x183d826f0
   180d307a1:	48 8d 3d 28 1c de 01 	lea    rdi,[rip+0x1de1c28]        # 0x182b123d0
   180d307a8:	0f 84 07 06 00 00    	je     0x180d30db5
   180d307ae:	4a 8b 04 e0          	mov    rax,QWORD PTR [rax+r12*8]
   180d307b2:	8b 04 01             	mov    eax,DWORD PTR [rcx+rax*1]
   180d307b5:	39 05 45 1f 05 03    	cmp    DWORD PTR [rip+0x3051f45],eax        # 0x183d82700
   180d307bb:	0f 8f 7e 06 00 00    	jg     0x180d30e3f
   180d307c1:	eb 04                	jmp    0x180d307c7
   180d307c3:	4c 8b 45 98          	mov    r8,QWORD PTR [rbp-0x68]
   180d307c7:	4d 85 c0             	test   r8,r8
   180d307ca:	75 05                	jne    0x180d307d1
   180d307cc:	48 8b cb             	mov    rcx,rbx
   180d307cf:	eb 19                	jmp    0x180d307ea
   180d307d1:	49 8b 00             	mov    rax,QWORD PTR [r8]
   180d307d4:	49 8b c8             	mov    rcx,r8
   180d307d7:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
   180d307da:	ff 90 18 01 00 00    	call   QWORD PTR [rax+0x118]
   180d307e0:	48 85 c0             	test   rax,rax
   180d307e3:	48 8b cb             	mov    rcx,rbx
   180d307e6:	48 0f 45 c8          	cmovne rcx,rax
   180d307ea:	e8 41 ed 8e ff       	call   0x18061f530
   180d307ef:	41 8b 4d 48          	mov    ecx,DWORD PTR [r13+0x48]
   180d307f3:	48 8b f8             	mov    rdi,rax
   180d307f6:	c6 85 b0 00 00 00 00 	mov    BYTE PTR [rbp+0xb0],0x0
   180d307fd:	83 f9 ff             	cmp    ecx,0xffffffff
   180d30800:	74 4c                	je     0x180d3084e
   180d30802:	4c 8b 05 47 b7 c9 02 	mov    r8,QWORD PTR [rip+0x2c9b747]        # 0x1839cbf50
   180d30809:	4d 85 c0             	test   r8,r8
   180d3080c:	74 40                	je     0x180d3084e
   180d3080e:	83 f9 fe             	cmp    ecx,0xfffffffe
   180d30811:	74 2e                	je     0x180d30841
   180d30813:	8b c1                	mov    eax,ecx
   180d30815:	25 ff 7f 00 00       	and    eax,0x7fff
   180d3081a:	8b d0                	mov    edx,eax
   180d3081c:	48 c1 e8 09          	shr    rax,0x9
   180d30820:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   180d30824:	4d 85 c9             	test   r9,r9
   180d30827:	74 18                	je     0x180d30841
   180d30829:	81 e2 ff 01 00 00    	and    edx,0x1ff
   180d3082f:	48 6b c2 70          	imul   rax,rdx,0x70
   180d30833:	49 03 c1             	add    rax,r9
   180d30836:	74 09                	je     0x180d30841
   180d30838:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   180d3083b:	49 0f 45 c7          	cmovne rax,r15
   180d3083f:	eb 03                	jmp    0x180d30844
   180d30841:	49 8b c7             	mov    rax,r15
   180d30844:	48 85 c0             	test   rax,rax
   180d30847:	74 05                	je     0x180d3084e
   180d30849:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   180d3084c:	eb 03                	jmp    0x180d30851
   180d3084e:	49 8b cf             	mov    rcx,r15
   180d30851:	48 3b f9             	cmp    rdi,rcx
   180d30854:	48 8d 15 65 36 ef 01 	lea    rdx,[rip+0x1ef3665]        # 0x182c23ec0
   180d3085b:	48 8d 8d b0 00 00 00 	lea    rcx,[rbp+0xb0]
   180d30862:	41 b9 ff ff ff ff    	mov    r9d,0xffffffff
   180d30868:	41 b8 ff 00 00 00    	mov    r8d,0xff
   180d3086e:	74 07                	je     0x180d30877
   180d30870:	48 8d 15 59 36 ef 01 	lea    rdx,[rip+0x1ef3659]        # 0x182c23ed0
   180d30877:	ff 15 73 27 c7 01    	call   QWORD PTR [rip+0x1c72773]        # 0x1829a2ff0
   180d3087d:	49 8b cd             	mov    rcx,r13
   180d30880:	e8 1b 41 8f ff       	call   0x1806249a0
   180d30885:	8b 0d 2d 84 c9 01    	mov    ecx,DWORD PTR [rip+0x1c9842d]        # 0x1829c8cb8
   180d3088b:	4c 8d 45 f0          	lea    r8,[rbp-0x10]
   180d3088f:	48 8b d8             	mov    rbx,rax
   180d30892:	89 4d f8             	mov    DWORD PTR [rbp-0x8],ecx
   180d30895:	48 8d 45 20          	lea    rax,[rbp+0x20]
   180d30899:	48 c7 44 24 78 33 00 	mov    QWORD PTR [rsp+0x78],0x33
   180d308a0:	00 00 
   180d308a2:	48 89 74 24 70       	mov    QWORD PTR [rsp+0x70],rsi
   180d308a7:	48 8d 4d 68          	lea    rcx,[rbp+0x68]
   180d308ab:	0f 10 44 24 70       	movups xmm0,XMMWORD PTR [rsp+0x70]
   180d308b0:	4c 89 75 80          	mov    QWORD PTR [rbp-0x80],r14
   180d308b4:	41 b1 03             	mov    r9b,0x3
   180d308b7:	f2 0f 10 4d 80       	movsd  xmm1,QWORD PTR [rbp-0x80]
   180d308bc:	48 8b d7             	mov    rdx,rdi
   180d308bf:	0f 29 45 20          	movaps XMMWORD PTR [rbp+0x20],xmm0
   180d308c3:	f2 0f 10 05 e5 83 c9 	movsd  xmm0,QWORD PTR [rip+0x1c983e5]        # 0x1829c8cb0
   180d308ca:	01 
   180d308cb:	f2 0f 11 45 f0       	movsd  QWORD PTR [rbp-0x10],xmm0
   180d308d0:	f2 0f 11 4d 30       	movsd  QWORD PTR [rbp+0x30],xmm1
   180d308d5:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180d308da:	e8 c1 73 2a 01       	call   0x181fd7ca0
   180d308df:	48 8d 55 68          	lea    rdx,[rbp+0x68]
   180d308e3:	48 8b cb             	mov    rcx,rbx
   180d308e6:	e8 c5 87 8c ff       	call   0x1805f90b0
   180d308eb:	84 c0                	test   al,al
   180d308ed:	74 20                	je     0x180d3090f
   180d308ef:	41 b9 ff ff ff ff    	mov    r9d,0xffffffff
   180d308f5:	48 8d 15 64 36 ef 01 	lea    rdx,[rip+0x1ef3664]        # 0x182c23f60
   180d308fc:	41 b8 ff 00 00 00    	mov    r8d,0xff
   180d30902:	48 8d 8d b0 00 00 00 	lea    rcx,[rbp+0xb0]
   180d30909:	ff 15 e1 26 c7 01    	call   QWORD PTR [rip+0x1c726e1]        # 0x1829a2ff0
   180d3090f:	49 8b cd             	mov    rcx,r13
   180d30912:	e8 89 40 8f ff       	call   0x1806249a0
   180d30917:	8b 0d 9b 83 c9 01    	mov    ecx,DWORD PTR [rip+0x1c9839b]        # 0x1829c8cb8
   180d3091d:	4c 8d 45 00          	lea    r8,[rbp+0x0]
   180d30921:	48 8b d8             	mov    rbx,rax
   180d30924:	89 4d 08             	mov    DWORD PTR [rbp+0x8],ecx
   180d30927:	48 8d 45 20          	lea    rax,[rbp+0x20]
   180d3092b:	48 c7 44 24 78 39 00 	mov    QWORD PTR [rsp+0x78],0x39
   180d30932:	00 00 
   180d30934:	48 89 74 24 70       	mov    QWORD PTR [rsp+0x70],rsi
   180d30939:	48 8d 4d 68          	lea    rcx,[rbp+0x68]
   180d3093d:	0f 10 44 24 70       	movups xmm0,XMMWORD PTR [rsp+0x70]
   180d30942:	4c 89 75 80          	mov    QWORD PTR [rbp-0x80],r14
   180d30946:	41 b1 03             	mov    r9b,0x3
   180d30949:	f2 0f 10 4d 80       	movsd  xmm1,QWORD PTR [rbp-0x80]
   180d3094e:	48 8b d7             	mov    rdx,rdi
   180d30951:	0f 29 45 20          	movaps XMMWORD PTR [rbp+0x20],xmm0
   180d30955:	f2 0f 10 05 53 83 c9 	movsd  xmm0,QWORD PTR [rip+0x1c98353]        # 0x1829c8cb0
   180d3095c:	01 
   180d3095d:	f2 0f 11 45 00       	movsd  QWORD PTR [rbp+0x0],xmm0
   180d30962:	f2 0f 11 4d 30       	movsd  QWORD PTR [rbp+0x30],xmm1
   180d30967:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180d3096c:	e8 2f 73 2a 01       	call   0x181fd7ca0
   180d30971:	48 8d 55 68          	lea    rdx,[rbp+0x68]
   180d30975:	48 8b cb             	mov    rcx,rbx
   180d30978:	e8 33 87 8c ff       	call   0x1805f90b0
   180d3097d:	84 c0                	test   al,al
   180d3097f:	74 0b                	je     0x180d3098c
   180d30981:	41 8b f7             	mov    esi,r15d
   180d30984:	41 be ff 00 00 00    	mov    r14d,0xff
   180d3098a:	eb 70                	jmp    0x180d309fc
   180d3098c:	41 8b 4d 48          	mov    ecx,DWORD PTR [r13+0x48]
   180d30990:	83 f9 ff             	cmp    ecx,0xffffffff
   180d30993:	74 4c                	je     0x180d309e1
   180d30995:	4c 8b 05 b4 b5 c9 02 	mov    r8,QWORD PTR [rip+0x2c9b5b4]        # 0x1839cbf50
   180d3099c:	4d 85 c0             	test   r8,r8
   180d3099f:	74 40                	je     0x180d309e1
   180d309a1:	83 f9 fe             	cmp    ecx,0xfffffffe
   180d309a4:	74 2e                	je     0x180d309d4
   180d309a6:	8b c1                	mov    eax,ecx
   180d309a8:	25 ff 7f 00 00       	and    eax,0x7fff
   180d309ad:	8b d0                	mov    edx,eax
   180d309af:	48 c1 e8 09          	shr    rax,0x9
   180d309b3:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   180d309b7:	4d 85 c9             	test   r9,r9
   180d309ba:	74 18                	je     0x180d309d4
   180d309bc:	81 e2 ff 01 00 00    	and    edx,0x1ff
   180d309c2:	48 6b c2 70          	imul   rax,rdx,0x70
   180d309c6:	49 03 c1             	add    rax,r9
   180d309c9:	74 09                	je     0x180d309d4
   180d309cb:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   180d309ce:	49 0f 45 c7          	cmovne rax,r15
   180d309d2:	eb 03                	jmp    0x180d309d7
   180d309d4:	49 8b c7             	mov    rax,r15
   180d309d7:	48 85 c0             	test   rax,rax
   180d309da:	74 05                	je     0x180d309e1
   180d309dc:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   180d309df:	eb 03                	jmp    0x180d309e4
   180d309e1:	49 8b cf             	mov    rcx,r15
   180d309e4:	be ff 00 00 00       	mov    esi,0xff
   180d309e9:	48 3b f9             	cmp    rdi,rcx
   180d309ec:	75 05                	jne    0x180d309f3
   180d309ee:	45 8b f7             	mov    r14d,r15d
   180d309f1:	eb 09                	jmp    0x180d309fc
   180d309f3:	41 be 64 00 00 00    	mov    r14d,0x64
   180d309f9:	45 8b fe             	mov    r15d,r14d
   180d309fc:	48 8b cf             	mov    rcx,rdi
   180d309ff:	e8 8c c1 0e 00       	call   0x180e1cb90
   180d30a04:	41 0f 28 d9          	movaps xmm3,xmm9
   180d30a08:	48 8d 95 b0 00 00 00 	lea    rdx,[rbp+0xb0]
   180d30a0f:	45 33 c0             	xor    r8d,r8d
   180d30a12:	48 8d 4c 24 50       	lea    rcx,[rsp+0x50]
   180d30a17:	f2 0f 10 00          	movsd  xmm0,QWORD PTR [rax]
   180d30a1b:	f2 0f 11 44 24 50    	movsd  QWORD PTR [rsp+0x50],xmm0
   180d30a21:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
   180d30a24:	89 44 24 58          	mov    DWORD PTR [rsp+0x58],eax
   180d30a28:	e8 c3 b9 08 01       	call   0x181dbc3f0
   180d30a2d:	48 8b 05 e4 fa 04 03 	mov    rax,QWORD PTR [rip+0x304fae4]        # 0x183d80518
   180d30a34:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   180d30a38:	0f 84 af 00 00 00    	je     0x180d30aed
   180d30a3e:	49 8b cd             	mov    rcx,r13
   180d30a41:	e8 5a 3f 8f ff       	call   0x1806249a0
   180d30a46:	48 8d 55 40          	lea    rdx,[rbp+0x40]
   180d30a4a:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   180d30a4d:	4c 8b 81 c8 05 00 00 	mov    r8,QWORD PTR [rcx+0x5c8]
   180d30a54:	48 8b c8             	mov    rcx,rax
   180d30a57:	41 ff d0             	call   r8
   180d30a5a:	49 8b 4d 38          	mov    rcx,QWORD PTR [r13+0x38]
   180d30a5e:	48 8b d8             	mov    rbx,rax
   180d30a61:	e8 2a c1 0e 00       	call   0x180e1cb90
   180d30a66:	f3 0f 10 4b 04       	movss  xmm1,DWORD PTR [rbx+0x4]
   180d30a6b:	48 8d 54 24 50       	lea    rdx,[rsp+0x50]
   180d30a70:	f3 0f 10 63 08       	movss  xmm4,DWORD PTR [rbx+0x8]
   180d30a75:	48 8d 4d a0          	lea    rcx,[rbp-0x60]
   180d30a79:	f3 0f 10 03          	movss  xmm0,DWORD PTR [rbx]
   180d30a7d:	44 8b ce             	mov    r9d,esi
   180d30a80:	f3 0f 10 50 08       	movss  xmm2,DWORD PTR [rax+0x8]
   180d30a85:	f3 0f 10 58 04       	movss  xmm3,DWORD PTR [rax+0x4]
   180d30a8a:	f3 0f 58 e2          	addss  xmm4,xmm2
   180d30a8e:	f3 0f 58 00          	addss  xmm0,DWORD PTR [rax]
   180d30a92:	f3 44 0f 11 4c 24 40 	movss  DWORD PTR [rsp+0x40],xmm9
   180d30a99:	f3 0f 58 d9          	addss  xmm3,xmm1
   180d30a9d:	c6 44 24 38 00       	mov    BYTE PTR [rsp+0x38],0x0
   180d30aa2:	41 0f 28 d4          	movaps xmm2,xmm12
   180d30aa6:	c7 44 24 30 ff 00 00 	mov    DWORD PTR [rsp+0x30],0xff
   180d30aad:	00 
   180d30aae:	f3 41 0f 59 e2       	mulss  xmm4,xmm10
   180d30ab3:	44 89 7c 24 28       	mov    DWORD PTR [rsp+0x28],r15d
   180d30ab8:	f3 41 0f 59 da       	mulss  xmm3,xmm10
   180d30abd:	44 89 74 24 20       	mov    DWORD PTR [rsp+0x20],r14d
   180d30ac2:	f3 41 0f 59 c2       	mulss  xmm0,xmm10
   180d30ac7:	f3 0f 11 5d a4       	movss  DWORD PTR [rbp-0x5c],xmm3
   180d30acc:	f3 0f 11 65 a8       	movss  DWORD PTR [rbp-0x58],xmm4
   180d30ad1:	f3 0f 11 45 a0       	movss  DWORD PTR [rbp-0x60],xmm0
   180d30ad6:	e8 35 31 07 01       	call   0x181da3c10
   180d30adb:	48 8d 4d 90          	lea    rcx,[rbp-0x70]
   180d30adf:	e8 ac ea 8e ff       	call   0x18061f590
   180d30ae4:	4c 8b 45 98          	mov    r8,QWORD PTR [rbp-0x68]
   180d30ae8:	e9 8a fc ff ff       	jmp    0x180d30777
   180d30aed:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   180d30af0:	48 8b cf             	mov    rcx,rdi
   180d30af3:	ff 90 70 05 00 00    	call   QWORD PTR [rax+0x570]
   180d30af9:	48 8b f8             	mov    rdi,rax
   180d30afc:	48 85 c0             	test   rax,rax
   180d30aff:	0f 84 9e 02 00 00    	je     0x180d30da3
   180d30b05:	48 8b 10             	mov    rdx,QWORD PTR [rax]
   180d30b08:	48 8b c8             	mov    rcx,rax
   180d30b0b:	ff 92 38 05 00 00    	call   QWORD PTR [rdx+0x538]
   180d30b11:	84 c0                	test   al,al
   180d30b13:	0f 84 30 02 00 00    	je     0x180d30d49
   180d30b19:	48 8b cf             	mov    rcx,rdi
   180d30b1c:	e8 6f c0 0e 00       	call   0x180e1cb90
   180d30b21:	f3 0f 10 54 24 50    	movss  xmm2,DWORD PTR [rsp+0x50]
   180d30b27:	f3 0f 10 5c 24 54    	movss  xmm3,DWORD PTR [rsp+0x54]
   180d30b2d:	f2 0f 10 08          	movsd  xmm1,QWORD PTR [rax]
   180d30b31:	0f 28 c1             	movaps xmm0,xmm1
   180d30b34:	f2 0f 11 4c 24 70    	movsd  QWORD PTR [rsp+0x70],xmm1
   180d30b3a:	f3 0f 5c d1          	subss  xmm2,xmm1
   180d30b3e:	0f c6 c0 55          	shufps xmm0,xmm0,0x55
   180d30b42:	f3 0f 10 4c 24 58    	movss  xmm1,DWORD PTR [rsp+0x58]
   180d30b48:	f3 0f 5c d8          	subss  xmm3,xmm0
   180d30b4c:	f3 0f 5c 48 08       	subss  xmm1,DWORD PTR [rax+0x8]
   180d30b51:	f3 0f 59 d2          	mulss  xmm2,xmm2
   180d30b55:	f3 0f 59 db          	mulss  xmm3,xmm3
   180d30b59:	f3 0f 59 c9          	mulss  xmm1,xmm1
   180d30b5d:	f3 0f 58 da          	addss  xmm3,xmm2
   180d30b61:	f3 0f 58 d9          	addss  xmm3,xmm1
   180d30b65:	41 0f 2f db          	comiss xmm3,xmm11
   180d30b69:	0f 87 da 01 00 00    	ja     0x180d30d49
   180d30b6f:	48 8d 55 b0          	lea    rdx,[rbp-0x50]
   180d30b73:	48 8b cf             	mov    rcx,rdi
   180d30b76:	e8 25 24 01 01       	call   0x181d42fa0
   180d30b7b:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   180d30b7e:	48 8d 55 4c          	lea    rdx,[rbp+0x4c]
   180d30b82:	48 8b cf             	mov    rcx,rdi
   180d30b85:	ff 90 c8 05 00 00    	call   QWORD PTR [rax+0x5c8]
   180d30b8b:	f3 0f 10 7d b0       	movss  xmm7,DWORD PTR [rbp-0x50]
   180d30b90:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
   180d30b94:	f3 0f 10 4d b4       	movss  xmm1,DWORD PTR [rbp-0x4c]
   180d30b99:	48 8d 4d cc          	lea    rcx,[rbp-0x34]
   180d30b9d:	f3 44 0f 10 45 b8    	movss  xmm8,DWORD PTR [rbp-0x48]
   180d30ba3:	0f 28 f1             	movaps xmm6,xmm1
   180d30ba6:	0f 28 d9             	movaps xmm3,xmm1
   180d30ba9:	f3 41 0f 59 f5       	mulss  xmm6,xmm13
   180d30bae:	45 8b ce             	mov    r9d,r14d
   180d30bb1:	44 8b c6             	mov    r8d,esi
   180d30bb4:	0f 28 d7             	movaps xmm2,xmm7
   180d30bb7:	f3 41 0f 59 c9       	mulss  xmm1,xmm9
   180d30bbc:	f3 41 0f 59 d6       	mulss  xmm2,xmm14
   180d30bc1:	41 0f 28 e0          	movaps xmm4,xmm8
   180d30bc5:	0f 28 c7             	movaps xmm0,xmm7
   180d30bc8:	f3 45 0f 59 c1       	mulss  xmm8,xmm9
   180d30bcd:	f3 0f 58 10          	addss  xmm2,DWORD PTR [rax]
   180d30bd1:	f3 41 0f 59 c5       	mulss  xmm0,xmm13
   180d30bd6:	f3 41 0f 5c f0       	subss  xmm6,xmm8
   180d30bdb:	f3 41 0f 59 e6       	mulss  xmm4,xmm14
   180d30be0:	f3 44 0f 5c c0       	subss  xmm8,xmm0
   180d30be5:	f3 41 0f 59 f9       	mulss  xmm7,xmm9
   180d30bea:	0f 28 c2             	movaps xmm0,xmm2
   180d30bed:	f3 41 0f 59 de       	mulss  xmm3,xmm14
   180d30bf2:	f3 0f 58 60 08       	addss  xmm4,DWORD PTR [rax+0x8]
   180d30bf7:	f3 0f 5c c6          	subss  xmm0,xmm6
   180d30bfb:	f3 44 0f 11 4c 24 30 	movss  DWORD PTR [rsp+0x30],xmm9
   180d30c02:	f3 0f 58 58 04       	addss  xmm3,DWORD PTR [rax+0x4]
   180d30c07:	f3 0f 5c f9          	subss  xmm7,xmm1
   180d30c0b:	f3 0f 11 54 24 60    	movss  DWORD PTR [rsp+0x60],xmm2
   180d30c11:	f3 0f 58 d6          	addss  xmm2,xmm6
   180d30c15:	c6 44 24 28 00       	mov    BYTE PTR [rsp+0x28],0x0
   180d30c1a:	f3 0f 11 64 24 68    	movss  DWORD PTR [rsp+0x68],xmm4
   180d30c20:	f3 41 0f 5c c1       	subss  xmm0,xmm9
   180d30c25:	44 89 7c 24 20       	mov    DWORD PTR [rsp+0x20],r15d
   180d30c2a:	0f 28 cb             	movaps xmm1,xmm3
   180d30c2d:	f3 0f 11 5c 24 64    	movss  DWORD PTR [rsp+0x64],xmm3
   180d30c33:	f3 41 0f 5c c8       	subss  xmm1,xmm8
   180d30c38:	f3 41 0f 58 d1       	addss  xmm2,xmm9
   180d30c3d:	f3 0f 11 45 c0       	movss  DWORD PTR [rbp-0x40],xmm0
   180d30c42:	0f 28 c4             	movaps xmm0,xmm4
   180d30c45:	f3 0f 5c c7          	subss  xmm0,xmm7
   180d30c49:	f3 41 0f 5c c9       	subss  xmm1,xmm9
   180d30c4e:	f3 0f 11 55 cc       	movss  DWORD PTR [rbp-0x34],xmm2
   180d30c53:	f3 41 0f 5c c5       	subss  xmm0,xmm13
   180d30c58:	f3 0f 11 4d c4       	movss  DWORD PTR [rbp-0x3c],xmm1
   180d30c5d:	f3 0f 11 45 c8       	movss  DWORD PTR [rbp-0x38],xmm0
   180d30c62:	41 0f 28 c0          	movaps xmm0,xmm8
   180d30c66:	f3 0f 58 c3          	addss  xmm0,xmm3
   180d30c6a:	f3 41 0f 58 c1       	addss  xmm0,xmm9
   180d30c6f:	f3 0f 11 45 d0       	movss  DWORD PTR [rbp-0x30],xmm0
   180d30c74:	0f 28 c7             	movaps xmm0,xmm7
   180d30c77:	f3 0f 58 c4          	addss  xmm0,xmm4
   180d30c7b:	f3 41 0f 58 c5       	addss  xmm0,xmm13
   180d30c80:	f3 0f 11 45 d4       	movss  DWORD PTR [rbp-0x2c],xmm0
   180d30c85:	e8 16 c0 07 01       	call   0x181dacca0
   180d30c8a:	f3 0f 10 54 24 60    	movss  xmm2,DWORD PTR [rsp+0x60]
   180d30c90:	f3 0f 10 64 24 64    	movss  xmm4,DWORD PTR [rsp+0x64]
   180d30c96:	0f 28 c2             	movaps xmm0,xmm2
   180d30c99:	f3 0f 10 5c 24 68    	movss  xmm3,DWORD PTR [rsp+0x68]
   180d30c9f:	f3 0f 5c c6          	subss  xmm0,xmm6
   180d30ca3:	0f 28 cc             	movaps xmm1,xmm4
   180d30ca6:	f3 0f 58 f2          	addss  xmm6,xmm2
   180d30caa:	f3 41 0f 5c c8       	subss  xmm1,xmm8
   180d30caf:	f3 41 0f 58 c1       	addss  xmm0,xmm9
   180d30cb4:	f3 41 0f 5c f1       	subss  xmm6,xmm9
   180d30cb9:	f3 41 0f 58 c9       	addss  xmm1,xmm9
   180d30cbe:	f3 0f 11 45 d8       	movss  DWORD PTR [rbp-0x28],xmm0
   180d30cc3:	0f 28 c3             	movaps xmm0,xmm3
   180d30cc6:	f3 0f 5c c7          	subss  xmm0,xmm7
   180d30cca:	f3 0f 11 75 e4       	movss  DWORD PTR [rbp-0x1c],xmm6
   180d30ccf:	f3 0f 11 4d dc       	movss  DWORD PTR [rbp-0x24],xmm1
   180d30cd4:	f3 41 0f 58 c5       	addss  xmm0,xmm13
   180d30cd9:	f3 0f 11 45 e0       	movss  DWORD PTR [rbp-0x20],xmm0
   180d30cde:	f3 44 0f 11 4c 24 30 	movss  DWORD PTR [rsp+0x30],xmm9
   180d30ce5:	f3 41 0f 58 e0       	addss  xmm4,xmm8
   180d30cea:	f3 0f 58 df          	addss  xmm3,xmm7
   180d30cee:	c6 44 24 28 00       	mov    BYTE PTR [rsp+0x28],0x0
   180d30cf3:	45 8b ce             	mov    r9d,r14d
   180d30cf6:	44 89 7c 24 20       	mov    DWORD PTR [rsp+0x20],r15d
   180d30cfb:	44 8b c6             	mov    r8d,esi
   180d30cfe:	48 8d 55 d8          	lea    rdx,[rbp-0x28]
   180d30d02:	48 8d 4d e4          	lea    rcx,[rbp-0x1c]
   180d30d06:	f3 41 0f 5c e1       	subss  xmm4,xmm9
   180d30d0b:	f3 41 0f 5c dd       	subss  xmm3,xmm13
   180d30d10:	f3 0f 11 65 e8       	movss  DWORD PTR [rbp-0x18],xmm4
   180d30d15:	f3 0f 11 5d ec       	movss  DWORD PTR [rbp-0x14],xmm3
   180d30d1a:	e8 81 bf 07 01       	call   0x181dacca0
   180d30d1f:	41 0f 28 d9          	movaps xmm3,xmm9
   180d30d23:	48 8d 95 b0 00 00 00 	lea    rdx,[rbp+0xb0]
   180d30d2a:	45 33 c0             	xor    r8d,r8d
   180d30d2d:	48 8d 4c 24 60       	lea    rcx,[rsp+0x60]
   180d30d32:	e8 b9 b6 08 01       	call   0x181dbc3f0
   180d30d37:	48 8d 4d 90          	lea    rcx,[rbp-0x70]
   180d30d3b:	e8 50 e8 8e ff       	call   0x18061f590
   180d30d40:	4c 8b 45 98          	mov    r8,QWORD PTR [rbp-0x68]
   180d30d44:	e9 2e fa ff ff       	jmp    0x180d30777
   180d30d49:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   180d30d4c:	48 8b cf             	mov    rcx,rdi
   180d30d4f:	ff 90 b0 0a 00 00    	call   QWORD PTR [rax+0xab0]
   180d30d55:	8b d0                	mov    edx,eax
   180d30d57:	48 8d 4d 58          	lea    rcx,[rbp+0x58]
   180d30d5b:	e8 70 54 f8 00       	call   0x181cb61d0
   180d30d60:	48 8b 17             	mov    rdx,QWORD PTR [rdi]
   180d30d63:	48 8b cf             	mov    rcx,rdi
   180d30d66:	48 8b d8             	mov    rbx,rax
   180d30d69:	ff 92 b0 0a 00 00    	call   QWORD PTR [rdx+0xab0]
   180d30d6f:	8b d0                	mov    edx,eax
   180d30d71:	48 8d 4d 10          	lea    rcx,[rbp+0x10]
   180d30d75:	e8 86 54 f8 00       	call   0x181cb6200
   180d30d7a:	f3 44 0f 11 4c 24 38 	movss  DWORD PTR [rsp+0x38],xmm9
   180d30d81:	48 8d 4c 24 50       	lea    rcx,[rsp+0x50]
   180d30d86:	c6 44 24 30 00       	mov    BYTE PTR [rsp+0x30],0x0
   180d30d8b:	44 8b ce             	mov    r9d,esi
   180d30d8e:	44 89 7c 24 28       	mov    DWORD PTR [rsp+0x28],r15d
   180d30d93:	4c 8b c3             	mov    r8,rbx
   180d30d96:	48 8b d0             	mov    rdx,rax
   180d30d99:	44 89 74 24 20       	mov    DWORD PTR [rsp+0x20],r14d
   180d30d9e:	e8 2d ae 06 01       	call   0x181d9bbd0
   180d30da3:	48 8d 4d 90          	lea    rcx,[rbp-0x70]
   180d30da7:	e8 e4 e7 8e ff       	call   0x18061f590
   180d30dac:	4c 8b 45 98          	mov    r8,QWORD PTR [rbp-0x68]
   180d30db0:	e9 c2 f9 ff ff       	jmp    0x180d30777
   180d30db5:	0f 28 bc 24 20 03 00 	movaps xmm7,XMMWORD PTR [rsp+0x320]
   180d30dbc:	00 
   180d30dbd:	44 0f 28 84 24 10 03 	movaps xmm8,XMMWORD PTR [rsp+0x310]
   180d30dc4:	00 00 
   180d30dc6:	0f 28 b4 24 30 03 00 	movaps xmm6,XMMWORD PTR [rsp+0x330]
   180d30dcd:	00 
   180d30dce:	44 0f 28 94 24 f0 02 	movaps xmm10,XMMWORD PTR [rsp+0x2f0]
   180d30dd5:	00 00 
   180d30dd7:	44 0f 28 8c 24 00 03 	movaps xmm9,XMMWORD PTR [rsp+0x300]
   180d30dde:	00 00 
   180d30de0:	44 0f 28 9c 24 e0 02 	movaps xmm11,XMMWORD PTR [rsp+0x2e0]
   180d30de7:	00 00 
   180d30de9:	44 0f 28 a4 24 d0 02 	movaps xmm12,XMMWORD PTR [rsp+0x2d0]
   180d30df0:	00 00 
   180d30df2:	44 0f 28 ac 24 c0 02 	movaps xmm13,XMMWORD PTR [rsp+0x2c0]
   180d30df9:	00 00 
   180d30dfb:	4c 8b bc 24 40 03 00 	mov    r15,QWORD PTR [rsp+0x340]
   180d30e02:	00 
   180d30e03:	4c 8b b4 24 48 03 00 	mov    r14,QWORD PTR [rsp+0x348]
   180d30e0a:	00 
   180d30e0b:	4c 8b a4 24 50 03 00 	mov    r12,QWORD PTR [rsp+0x350]
   180d30e12:	00 
   180d30e13:	48 8b bc 24 88 03 00 	mov    rdi,QWORD PTR [rsp+0x388]
   180d30e1a:	00 
   180d30e1b:	48 8b b4 24 80 03 00 	mov    rsi,QWORD PTR [rsp+0x380]
   180d30e22:	00 
   180d30e23:	48 8b 9c 24 70 03 00 	mov    rbx,QWORD PTR [rsp+0x370]
   180d30e2a:	00 
   180d30e2b:	44 0f 28 b4 24 b0 02 	movaps xmm14,XMMWORD PTR [rsp+0x2b0]
   180d30e32:	00 00 
   180d30e34:	48 81 c4 58 03 00 00 	add    rsp,0x358
   180d30e3b:	41 5d                	pop    r13
   180d30e3d:	5d                   	pop    rbp

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d30e3e <.text+0xd2fe3e>:
   180d30e3e:	c3                   	ret

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d30e3f <.text+0xd2fe3f>:
   180d30e3f:	48 8d 0d ba 18 05 03 	lea    rcx,[rip+0x30518ba]        # 0x183d82700
   180d30e46:	e8 71 c4 b9 01       	call   0x1828cd2bc
   180d30e4b:	83 3d ae 18 05 03 ff 	cmp    DWORD PTR [rip+0x30518ae],0xffffffff        # 0x183d82700
   180d30e52:	0f 85 6b f9 ff ff    	jne    0x180d307c3
   180d30e58:	48 8d 0d 51 84 c1 01 	lea    rcx,[rip+0x1c18451]        # 0x1829492b0
   180d30e5f:	48 89 3d 8a 18 05 03 	mov    QWORD PTR [rip+0x305188a],rdi        # 0x183d826f0
   180d30e66:	c7 05 88 18 05 03 ff 	mov    DWORD PTR [rip+0x3051888],0xffffffff        # 0x183d826f8
   180d30e6d:	ff ff ff 
   180d30e70:	e8 43 c8 b9 01       	call   0x1828cd6b8
   180d30e75:	48 8d 0d 84 18 05 03 	lea    rcx,[rip+0x3051884]        # 0x183d82700
   180d30e7c:	e8 cf c3 b9 01       	call   0x1828cd250
   180d30e81:	e9 3d f9 ff ff       	jmp    0x180d307c3
