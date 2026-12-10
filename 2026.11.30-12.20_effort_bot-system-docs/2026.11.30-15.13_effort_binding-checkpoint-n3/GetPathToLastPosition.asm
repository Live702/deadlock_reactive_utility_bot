
bot-6883/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180610680 <.text+0x60f680>:
   180610680:	40 55                	rex push rbp
   180610682:	53                   	push   rbx
   180610683:	56                   	push   rsi
   180610684:	41 55                	push   r13
   180610686:	48 8d ac 24 68 f7 ff 	lea    rbp,[rsp-0x898]
   18061068d:	ff 
   18061068e:	48 81 ec 98 09 00 00 	sub    rsp,0x998
   180610695:	41 0f b7 d8          	movzx  ebx,r8w
   180610699:	48 8d 95 c0 08 00 00 	lea    rdx,[rbp+0x8c0]
   1806106a0:	48 8b f1             	mov    rsi,rcx
   1806106a3:	45 33 c0             	xor    r8d,r8d
   1806106a6:	48 81 c1 08 0e 00 00 	add    rcx,0xe08
   1806106ad:	e8 be 29 0e 00       	call   0x1806f3070
   1806106b2:	66 85 db             	test   bx,bx
   1806106b5:	0f 85 82 0d 00 00    	jne    0x18061143d
   1806106bb:	f3 0f 10 86 a0 0d 00 	movss  xmm0,DWORD PTR [rsi+0xda0]
   1806106c2:	00 
   1806106c3:	48 89 bc 24 c8 09 00 	mov    QWORD PTR [rsp+0x9c8],rdi
   1806106ca:	00 
   1806106cb:	4c 89 a4 24 90 09 00 	mov    QWORD PTR [rsp+0x990],r12
   1806106d2:	00 
   1806106d3:	4c 89 b4 24 88 09 00 	mov    QWORD PTR [rsp+0x988],r14
   1806106da:	00 
   1806106db:	45 33 f6             	xor    r14d,r14d
   1806106de:	4c 89 bc 24 80 09 00 	mov    QWORD PTR [rsp+0x980],r15
   1806106e5:	00 
   1806106e6:	41 8b fe             	mov    edi,r14d
   1806106e9:	0f 29 b4 24 70 09 00 	movaps XMMWORD PTR [rsp+0x970],xmm6
   1806106f0:	00 
   1806106f1:	f3 0f 10 35 83 b6 51 	movss  xmm6,DWORD PTR [rip+0x251b683]        # 0x182b2bd7c
   1806106f8:	02 
   1806106f9:	0f 29 bc 24 60 09 00 	movaps XMMWORD PTR [rsp+0x960],xmm7
   180610700:	00 
   180610701:	0f 28 de             	movaps xmm3,xmm6
   180610704:	0f 57 ff             	xorps  xmm7,xmm7
   180610707:	0f 2f c7             	comiss xmm0,xmm7
   18061070a:	76 1c                	jbe    0x180610728
   18061070c:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   18061070f:	48 8b ce             	mov    rcx,rsi
   180610712:	bf 04 00 00 00       	mov    edi,0x4
   180610717:	ff 90 a0 0e 00 00    	call   QWORD PTR [rax+0xea0]
   18061071d:	0f 28 d8             	movaps xmm3,xmm0
   180610720:	f3 0f 58 9e a0 0d 00 	addss  xmm3,DWORD PTR [rsi+0xda0]
   180610727:	00 
   180610728:	48 8b 9d c0 08 00 00 	mov    rbx,QWORD PTR [rbp+0x8c0]
   18061072f:	48 8d 05 8a a4 51 02 	lea    rax,[rip+0x251a48a]        # 0x182b2abc0
   180610736:	48 89 44 24 40       	mov    QWORD PTR [rsp+0x40],rax
   18061073b:	4c 8d a6 58 0d 00 00 	lea    r12,[rsi+0xd58]
   180610742:	48 8d 05 ef a5 51 02 	lea    rax,[rip+0x251a5ef]        # 0x182b2ad38
   180610749:	44 0f 29 84 24 50 09 	movaps XMMWORD PTR [rsp+0x950],xmm8
   180610750:	00 00 
   180610752:	48 89 44 24 50       	mov    QWORD PTR [rsp+0x50],rax
   180610757:	48 8d 95 c0 08 00 00 	lea    rdx,[rbp+0x8c0]
   18061075e:	f2 0f 10 4c 24 50    	movsd  xmm1,QWORD PTR [rsp+0x50]
   180610764:	48 8d 44 24 60       	lea    rax,[rsp+0x60]
   180610769:	48 89 44 24 30       	mov    QWORD PTR [rsp+0x30],rax
   18061076e:	48 8d 8d f0 03 00 00 	lea    rcx,[rbp+0x3f0]
   180610775:	48 c7 44 24 48 bf 02 	mov    QWORD PTR [rsp+0x48],0x2bf
   18061077c:	00 00 
   18061077e:	4d 8b c4             	mov    r8,r12
   180610781:	0f 10 44 24 40       	movups xmm0,XMMWORD PTR [rsp+0x40]
   180610786:	4c 89 74 24 28       	mov    QWORD PTR [rsp+0x28],r14
   18061078b:	89 7c 24 20          	mov    DWORD PTR [rsp+0x20],edi
   18061078f:	44 0f 29 8c 24 40 09 	movaps XMMWORD PTR [rsp+0x940],xmm9
   180610796:	00 00 
   180610798:	48 89 9d c0 08 00 00 	mov    QWORD PTR [rbp+0x8c0],rbx
   18061079f:	0f 29 44 24 60       	movaps XMMWORD PTR [rsp+0x60],xmm0
   1806107a4:	f2 0f 11 4c 24 70    	movsd  QWORD PTR [rsp+0x70],xmm1
   1806107aa:	e8 21 c9 06 00       	call   0x18067d0d0
   1806107af:	48 8b ce             	mov    rcx,rsi
   1806107b2:	e8 59 53 0e 00       	call   0x1806f5b10
   1806107b7:	44 0f b6 f8          	movzx  r15d,al
   1806107bb:	41 be 02 00 00 00    	mov    r14d,0x2
   1806107c1:	84 c0                	test   al,al
   1806107c3:	0f 84 c3 0a 00 00    	je     0x18061128c
   1806107c9:	48 8b 05 c8 e4 5e 03 	mov    rax,QWORD PTR [rip+0x35ee4c8]        # 0x183bfec98
   1806107d0:	48 8d 3d e4 3e 3d 02 	lea    rdi,[rip+0x23d3ee4]        # 0x1829e46bb
   1806107d7:	48 8b 50 58          	mov    rdx,QWORD PTR [rax+0x58]
   1806107db:	48 8b c7             	mov    rax,rdi
   1806107de:	48 85 d2             	test   rdx,rdx
   1806107e1:	48 0f 45 c2          	cmovne rax,rdx
   1806107e5:	80 38 00             	cmp    BYTE PTR [rax],0x0
   1806107e8:	0f 84 9e 0a 00 00    	je     0x18061128c
   1806107ee:	48 85 d2             	test   rdx,rdx
   1806107f1:	48 8b cf             	mov    rcx,rdi
   1806107f4:	48 0f 45 ca          	cmovne rcx,rdx
   1806107f8:	48 8d 15 61 a5 51 02 	lea    rdx,[rip+0x251a561]        # 0x182b2ad60
   1806107ff:	ff 15 e3 6b 3b 02    	call   QWORD PTR [rip+0x23b6be3]        # 0x1829c73e8
   180610805:	85 c0                	test   eax,eax
   180610807:	0f 84 7f 0a 00 00    	je     0x18061128c
   18061080d:	48 8b 05 84 e4 5e 03 	mov    rax,QWORD PTR [rip+0x35ee484]        # 0x183bfec98
   180610814:	48 8b cf             	mov    rcx,rdi
   180610817:	48 8b 50 58          	mov    rdx,QWORD PTR [rax+0x58]
   18061081b:	48 85 d2             	test   rdx,rdx
   18061081e:	48 0f 45 ca          	cmovne rcx,rdx
   180610822:	48 8d 15 1f 8c 51 02 	lea    rdx,[rip+0x2518c1f]        # 0x182b29448
   180610829:	ff 15 b9 6b 3b 02    	call   QWORD PTR [rip+0x23b6bb9]        # 0x1829c73e8
   18061082f:	85 c0                	test   eax,eax
   180610831:	0f 85 bb 00 00 00    	jne    0x1806108f2
   180610837:	48 8d 05 82 a3 51 02 	lea    rax,[rip+0x251a382]        # 0x182b2abc0
   18061083e:	48 c7 44 24 48 cd 02 	mov    QWORD PTR [rsp+0x48],0x2cd
   180610845:	00 00 
   180610847:	48 89 44 24 40       	mov    QWORD PTR [rsp+0x40],rax
   18061084c:	48 8d 15 e5 a4 51 02 	lea    rdx,[rip+0x251a4e5]        # 0x182b2ad38
   180610853:	0f 10 44 24 40       	movups xmm0,XMMWORD PTR [rsp+0x40]
   180610858:	48 89 54 24 50       	mov    QWORD PTR [rsp+0x50],rdx
   18061085d:	48 8d 44 24 60       	lea    rax,[rsp+0x60]
   180610862:	f2 0f 10 4c 24 50    	movsd  xmm1,QWORD PTR [rsp+0x50]
   180610868:	48 8d 95 c0 08 00 00 	lea    rdx,[rbp+0x8c0]
   18061086f:	45 33 c9             	xor    r9d,r9d
   180610872:	0f 29 44 24 60       	movaps XMMWORD PTR [rsp+0x60],xmm0
   180610877:	0f 28 d6             	movaps xmm2,xmm6
   18061087a:	48 89 9d c0 08 00 00 	mov    QWORD PTR [rbp+0x8c0],rbx
   180610881:	48 8d 4d a0          	lea    rcx,[rbp-0x60]
   180610885:	f2 0f 11 4c 24 70    	movsd  QWORD PTR [rsp+0x70],xmm1
   18061088b:	33 ff                	xor    edi,edi
   18061088d:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180610892:	e8 d9 c9 06 00       	call   0x18067d270
   180610897:	48 8d 54 24 60       	lea    rdx,[rsp+0x60]
   18061089c:	49 8b cc             	mov    rcx,r12
   18061089f:	e8 9c 4a 9f 01       	call   0x182005340
   1806108a4:	f3 0f 10 1d dc b4 51 	movss  xmm3,DWORD PTR [rip+0x251b4dc]        # 0x182b2bd88
   1806108ab:	02 
   1806108ac:	48 8d 54 24 60       	lea    rdx,[rsp+0x60]
   1806108b1:	f3 0f 10 15 97 ad 3e 	movss  xmm2,DWORD PTR [rip+0x23ead97]        # 0x1829fb650
   1806108b8:	02 
   1806108b9:	48 8d 4d a0          	lea    rcx,[rbp-0x60]
   1806108bd:	e8 de 7d 08 00       	call   0x1806986a0
   1806108c2:	48 8b 86 d0 0e 00 00 	mov    rax,QWORD PTR [rsi+0xed0]
   1806108c9:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
   1806108cd:	48 85 c0             	test   rax,rax
   1806108d0:	45 8b c7             	mov    r8d,r15d
   1806108d3:	48 8d 48 48          	lea    rcx,[rax+0x48]
   1806108d7:	48 0f 44 cf          	cmove  rcx,rdi
   1806108db:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1806108de:	ff 50 60             	call   QWORD PTR [rax+0x60]
   1806108e1:	48 8d 4d a0          	lea    rcx,[rbp-0x60]
   1806108e5:	44 8b f0             	mov    r14d,eax
   1806108e8:	e8 63 bd fc ff       	call   0x1805dc650
   1806108ed:	e9 c4 09 00 00       	jmp    0x1806112b6
   1806108f2:	48 8b 05 9f e3 5e 03 	mov    rax,QWORD PTR [rip+0x35ee39f]        # 0x183bfec98
   1806108f9:	48 8b cf             	mov    rcx,rdi
   1806108fc:	48 8b 50 58          	mov    rdx,QWORD PTR [rax+0x58]
   180610900:	48 85 d2             	test   rdx,rdx
   180610903:	48 0f 45 ca          	cmovne rcx,rdx
   180610907:	48 8d 15 5e a4 51 02 	lea    rdx,[rip+0x251a45e]        # 0x182b2ad6c
   18061090e:	ff 15 d4 6a 3b 02    	call   QWORD PTR [rip+0x23b6ad4]        # 0x1829c73e8
   180610914:	85 c0                	test   eax,eax
   180610916:	0f 85 ba 00 00 00    	jne    0x1806109d6
   18061091c:	48 8d 05 9d a2 51 02 	lea    rax,[rip+0x251a29d]        # 0x182b2abc0
   180610923:	48 c7 44 24 48 d3 02 	mov    QWORD PTR [rsp+0x48],0x2d3
   18061092a:	00 00 
   18061092c:	48 89 44 24 40       	mov    QWORD PTR [rsp+0x40],rax
   180610931:	48 8d 15 00 a4 51 02 	lea    rdx,[rip+0x251a400]        # 0x182b2ad38
   180610938:	0f 10 44 24 40       	movups xmm0,XMMWORD PTR [rsp+0x40]
   18061093d:	48 89 54 24 50       	mov    QWORD PTR [rsp+0x50],rdx
   180610942:	48 8d 44 24 60       	lea    rax,[rsp+0x60]
   180610947:	f2 0f 10 4c 24 50    	movsd  xmm1,QWORD PTR [rsp+0x50]
   18061094d:	48 8d 95 c0 08 00 00 	lea    rdx,[rbp+0x8c0]
   180610954:	45 33 c9             	xor    r9d,r9d
   180610957:	0f 29 44 24 60       	movaps XMMWORD PTR [rsp+0x60],xmm0
   18061095c:	0f 28 d6             	movaps xmm2,xmm6
   18061095f:	48 89 9d c0 08 00 00 	mov    QWORD PTR [rbp+0x8c0],rbx
   180610966:	48 8d 4d a0          	lea    rcx,[rbp-0x60]
   18061096a:	f2 0f 11 4c 24 70    	movsd  QWORD PTR [rsp+0x70],xmm1
   180610970:	33 ff                	xor    edi,edi
   180610972:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180610977:	e8 f4 c8 06 00       	call   0x18067d270
   18061097c:	f3 0f 10 0d 08 ad 3e 	movss  xmm1,DWORD PTR [rip+0x23ead08]        # 0x1829fb68c
   180610983:	02 
   180610984:	0f 57 c0             	xorps  xmm0,xmm0
   180610987:	ff 15 a3 68 3b 02    	call   QWORD PTR [rip+0x23b68a3]        # 0x1829c7230
   18061098d:	48 8d 54 24 60       	lea    rdx,[rsp+0x60]
   180610992:	49 8b cc             	mov    rcx,r12
   180610995:	0f 28 f0             	movaps xmm6,xmm0
   180610998:	e8 a3 49 9f 01       	call   0x182005340
   18061099d:	f3 0f 10 15 e3 b3 51 	movss  xmm2,DWORD PTR [rip+0x251b3e3]        # 0x182b2bd88
   1806109a4:	02 
   1806109a5:	48 8d 0d 8c c4 3d 02 	lea    rcx,[rip+0x23dc48c]        # 0x1829ece38
   1806109ac:	48 89 7c 24 38       	mov    QWORD PTR [rsp+0x38],rdi
   1806109b1:	48 8d 54 24 60       	lea    rdx,[rsp+0x60]
   1806109b6:	48 89 4c 24 30       	mov    QWORD PTR [rsp+0x30],rcx
   1806109bb:	0f 28 de             	movaps xmm3,xmm6
   1806109be:	89 7c 24 28          	mov    DWORD PTR [rsp+0x28],edi
   1806109c2:	48 8d 4d a0          	lea    rcx,[rbp-0x60]
   1806109c6:	f3 0f 11 7c 24 20    	movss  DWORD PTR [rsp+0x20],xmm7
   1806109cc:	e8 4f 7b 08 00       	call   0x180698520
   1806109d1:	e9 ec fe ff ff       	jmp    0x1806108c2
   1806109d6:	48 8b 05 bb e2 5e 03 	mov    rax,QWORD PTR [rip+0x35ee2bb]        # 0x183bfec98
   1806109dd:	48 8b cf             	mov    rcx,rdi
   1806109e0:	48 8b 50 58          	mov    rdx,QWORD PTR [rax+0x58]
   1806109e4:	48 85 d2             	test   rdx,rdx
   1806109e7:	48 0f 45 ca          	cmovne rcx,rdx
   1806109eb:	48 8d 15 86 a3 51 02 	lea    rdx,[rip+0x251a386]        # 0x182b2ad78
   1806109f2:	ff 15 f0 69 3b 02    	call   QWORD PTR [rip+0x23b69f0]        # 0x1829c73e8
   1806109f8:	85 c0                	test   eax,eax
   1806109fa:	0f 85 b4 00 00 00    	jne    0x180610ab4
   180610a00:	48 8d 05 b9 a1 51 02 	lea    rax,[rip+0x251a1b9]        # 0x182b2abc0
   180610a07:	48 c7 44 24 48 d9 02 	mov    QWORD PTR [rsp+0x48],0x2d9
   180610a0e:	00 00 
   180610a10:	48 89 44 24 40       	mov    QWORD PTR [rsp+0x40],rax
   180610a15:	48 8d 15 1c a3 51 02 	lea    rdx,[rip+0x251a31c]        # 0x182b2ad38
   180610a1c:	0f 10 44 24 40       	movups xmm0,XMMWORD PTR [rsp+0x40]
   180610a21:	48 89 54 24 50       	mov    QWORD PTR [rsp+0x50],rdx
   180610a26:	48 8d 44 24 60       	lea    rax,[rsp+0x60]
   180610a2b:	f2 0f 10 4c 24 50    	movsd  xmm1,QWORD PTR [rsp+0x50]
   180610a31:	48 8d 95 c0 08 00 00 	lea    rdx,[rbp+0x8c0]
   180610a38:	45 33 c9             	xor    r9d,r9d
   180610a3b:	0f 29 44 24 60       	movaps XMMWORD PTR [rsp+0x60],xmm0
   180610a40:	0f 28 d6             	movaps xmm2,xmm6
   180610a43:	48 89 9d c0 08 00 00 	mov    QWORD PTR [rbp+0x8c0],rbx
   180610a4a:	48 8d 4d a0          	lea    rcx,[rbp-0x60]
   180610a4e:	f2 0f 11 4c 24 70    	movsd  QWORD PTR [rsp+0x70],xmm1
   180610a54:	33 ff                	xor    edi,edi
   180610a56:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180610a5b:	e8 10 c8 06 00       	call   0x18067d270
   180610a60:	48 8d 54 24 60       	lea    rdx,[rsp+0x60]
   180610a65:	49 8b cc             	mov    rcx,r12
   180610a68:	e8 d3 48 9f 01       	call   0x182005340
   180610a6d:	48 8b ce             	mov    rcx,rsi
   180610a70:	e8 1b 8a 82 00       	call   0x180e39490
   180610a75:	48 8b ce             	mov    rcx,rsi
   180610a78:	48 8b d8             	mov    rbx,rax
   180610a7b:	e8 10 8a 82 00       	call   0x180e39490
   180610a80:	48 89 7c 24 38       	mov    QWORD PTR [rsp+0x38],rdi
   180610a85:	48 8d 0d ac c3 3d 02 	lea    rcx,[rip+0x23dc3ac]        # 0x1829ece38
   180610a8c:	48 89 4c 24 30       	mov    QWORD PTR [rsp+0x30],rcx
   180610a91:	4c 8d 4c 24 60       	lea    r9,[rsp+0x60]
   180610a96:	89 7c 24 28          	mov    DWORD PTR [rsp+0x28],edi
   180610a9a:	48 8d 4d a0          	lea    rcx,[rbp-0x60]
   180610a9e:	4c 8b c3             	mov    r8,rbx
   180610aa1:	f3 0f 11 7c 24 20    	movss  DWORD PTR [rsp+0x20],xmm7
   180610aa7:	48 8b d0             	mov    rdx,rax
   180610aaa:	e8 51 78 08 00       	call   0x180698300
   180610aaf:	e9 0e fe ff ff       	jmp    0x1806108c2
   180610ab4:	48 8b 05 dd e1 5e 03 	mov    rax,QWORD PTR [rip+0x35ee1dd]        # 0x183bfec98
   180610abb:	48 8b cf             	mov    rcx,rdi
   180610abe:	48 8b 50 58          	mov    rdx,QWORD PTR [rax+0x58]
   180610ac2:	48 85 d2             	test   rdx,rdx
   180610ac5:	48 0f 45 ca          	cmovne rcx,rdx
   180610ac9:	48 8d 15 b8 a2 51 02 	lea    rdx,[rip+0x251a2b8]        # 0x182b2ad88
   180610ad0:	ff 15 12 69 3b 02    	call   QWORD PTR [rip+0x23b6912]        # 0x1829c73e8
   180610ad6:	85 c0                	test   eax,eax
   180610ad8:	0f 85 67 01 00 00    	jne    0x180610c45
   180610ade:	48 8d 05 db a0 51 02 	lea    rax,[rip+0x251a0db]        # 0x182b2abc0
   180610ae5:	48 c7 44 24 48 df 02 	mov    QWORD PTR [rsp+0x48],0x2df
   180610aec:	00 00 
   180610aee:	48 89 44 24 40       	mov    QWORD PTR [rsp+0x40],rax
   180610af3:	48 8d 15 3e a2 51 02 	lea    rdx,[rip+0x251a23e]        # 0x182b2ad38
   180610afa:	0f 10 44 24 40       	movups xmm0,XMMWORD PTR [rsp+0x40]
   180610aff:	48 89 54 24 50       	mov    QWORD PTR [rsp+0x50],rdx
   180610b04:	48 8d 44 24 60       	lea    rax,[rsp+0x60]
   180610b09:	f2 0f 10 4c 24 50    	movsd  xmm1,QWORD PTR [rsp+0x50]
   180610b0f:	48 8d 95 c0 08 00 00 	lea    rdx,[rbp+0x8c0]
   180610b16:	45 33 c9             	xor    r9d,r9d
   180610b19:	0f 29 44 24 60       	movaps XMMWORD PTR [rsp+0x60],xmm0
   180610b1e:	0f 28 d6             	movaps xmm2,xmm6
   180610b21:	48 89 9d c0 08 00 00 	mov    QWORD PTR [rbp+0x8c0],rbx
   180610b28:	48 8d 4d a0          	lea    rcx,[rbp-0x60]
   180610b2c:	f2 0f 11 4c 24 70    	movsd  QWORD PTR [rsp+0x70],xmm1
   180610b32:	33 ff                	xor    edi,edi
   180610b34:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180610b39:	e8 32 c7 06 00       	call   0x18067d270
   180610b3e:	48 8d 54 24 60       	lea    rdx,[rsp+0x60]
   180610b43:	49 8b cc             	mov    rcx,r12
   180610b46:	e8 f5 47 9f 01       	call   0x182005340
   180610b4b:	48 8b ce             	mov    rcx,rsi
   180610b4e:	e8 3d 89 82 00       	call   0x180e39490
   180610b53:	f3 0f 10 74 24 60    	movss  xmm6,DWORD PTR [rsp+0x60]
   180610b59:	f3 44 0f 10 44 24 64 	movss  xmm8,DWORD PTR [rsp+0x64]
   180610b60:	f3 44 0f 10 4c 24 68 	movss  xmm9,DWORD PTR [rsp+0x68]
   180610b67:	f3 0f 5c 30          	subss  xmm6,DWORD PTR [rax]
   180610b6b:	f3 44 0f 5c 40 04    	subss  xmm8,DWORD PTR [rax+0x4]
   180610b71:	f3 44 0f 5c 48 08    	subss  xmm9,DWORD PTR [rax+0x8]
   180610b77:	0f 28 c6             	movaps xmm0,xmm6
   180610b7a:	0f 28 ce             	movaps xmm1,xmm6
   180610b7d:	41 0f 14 c0          	unpcklps xmm0,xmm8
   180610b81:	f2 0f 11 45 80       	movsd  QWORD PTR [rbp-0x80],xmm0
   180610b86:	41 0f 28 d1          	movaps xmm2,xmm9
   180610b8a:	41 0f 28 c0          	movaps xmm0,xmm8
   180610b8e:	f3 41 0f 59 d1       	mulss  xmm2,xmm9
   180610b93:	f3 41 0f 59 c0       	mulss  xmm0,xmm8
   180610b98:	f3 0f 59 ce          	mulss  xmm1,xmm6
   180610b9c:	f3 0f 58 d0          	addss  xmm2,xmm0
   180610ba0:	f3 44 0f 11 4d 88    	movss  DWORD PTR [rbp-0x78],xmm9
   180610ba6:	0f 57 c0             	xorps  xmm0,xmm0
   180610ba9:	f3 0f 58 d1          	addss  xmm2,xmm1
   180610bad:	0f 2e c2             	ucomiss xmm0,xmm2
   180610bb0:	77 09                	ja     0x180610bbb
   180610bb2:	0f 57 c0             	xorps  xmm0,xmm0
   180610bb5:	f3 0f 51 c2          	sqrtss xmm0,xmm2
   180610bb9:	eb 08                	jmp    0x180610bc3
   180610bbb:	0f 28 c2             	movaps xmm0,xmm2
   180610bbe:	e8 c5 f0 2e 02       	call   0x1828ffc88
   180610bc3:	f3 0f 10 0d d1 a9 3e 	movss  xmm1,DWORD PTR [rip+0x23ea9d1]        # 0x1829fb59c
   180610bca:	02 
   180610bcb:	0f 2f c8             	comiss xmm1,xmm0
   180610bce:	77 3a                	ja     0x180610c0a
   180610bd0:	0f 2f 05 c9 aa 3e 02 	comiss xmm0,DWORD PTR [rip+0x23eaac9]        # 0x1829fb6a0
   180610bd7:	77 31                	ja     0x180610c0a
   180610bd9:	f3 0f 10 15 23 aa 3e 	movss  xmm2,DWORD PTR [rip+0x23eaa23]        # 0x1829fb604
   180610be0:	02 
   180610be1:	f3 0f 5e d0          	divss  xmm2,xmm0
   180610be5:	0f 28 c2             	movaps xmm0,xmm2
   180610be8:	0f 28 ca             	movaps xmm1,xmm2
   180610beb:	f3 0f 59 c6          	mulss  xmm0,xmm6
   180610bef:	f3 41 0f 59 c8       	mulss  xmm1,xmm8
   180610bf4:	f3 41 0f 59 d1       	mulss  xmm2,xmm9
   180610bf9:	f3 0f 11 45 80       	movss  DWORD PTR [rbp-0x80],xmm0
   180610bfe:	f3 0f 11 4d 84       	movss  DWORD PTR [rbp-0x7c],xmm1
   180610c03:	f3 0f 11 55 88       	movss  DWORD PTR [rbp-0x78],xmm2
   180610c08:	eb 19                	jmp    0x180610c23
   180610c0a:	0f 2e c7             	ucomiss xmm0,xmm7
   180610c0d:	7a 0b                	jp     0x180610c1a
   180610c0f:	75 09                	jne    0x180610c1a
   180610c11:	48 89 7d 80          	mov    QWORD PTR [rbp-0x80],rdi
   180610c15:	89 7d 88             	mov    DWORD PTR [rbp-0x78],edi
   180610c18:	eb 09                	jmp    0x180610c23
   180610c1a:	48 8d 4d 80          	lea    rcx,[rbp-0x80]
   180610c1e:	e8 7d 41 fe 01       	call   0x1825f4da0
   180610c23:	f3 0f 10 1d 91 aa 3e 	movss  xmm3,DWORD PTR [rip+0x23eaa91]        # 0x1829fb6bc
   180610c2a:	02 
   180610c2b:	4c 8d 45 80          	lea    r8,[rbp-0x80]
   180610c2f:	f3 0f 10 0d 1d 25 4d 	movss  xmm1,DWORD PTR [rip+0x24d251d]        # 0x182ae3154
   180610c36:	02 
   180610c37:	48 8d 4d a0          	lea    rcx,[rbp-0x60]
   180610c3b:	e8 a0 6a 08 00       	call   0x1806976e0
   180610c40:	e9 7d fc ff ff       	jmp    0x1806108c2
   180610c45:	48 8b 05 4c e0 5e 03 	mov    rax,QWORD PTR [rip+0x35ee04c]        # 0x183bfec98
   180610c4c:	48 8b cf             	mov    rcx,rdi
   180610c4f:	48 8b 50 58          	mov    rdx,QWORD PTR [rax+0x58]
   180610c53:	48 85 d2             	test   rdx,rdx
   180610c56:	48 0f 45 ca          	cmovne rcx,rdx
   180610c5a:	48 8d 15 33 a1 51 02 	lea    rdx,[rip+0x251a133]        # 0x182b2ad94
   180610c61:	ff 15 81 67 3b 02    	call   QWORD PTR [rip+0x23b6781]        # 0x1829c73e8
   180610c67:	85 c0                	test   eax,eax
   180610c69:	0f 85 b8 00 00 00    	jne    0x180610d27
   180610c6f:	48 8d 54 24 60       	lea    rdx,[rsp+0x60]
   180610c74:	49 8b cc             	mov    rcx,r12
   180610c77:	e8 c4 46 9f 01       	call   0x182005340
   180610c7c:	48 8d 15 b5 a0 51 02 	lea    rdx,[rip+0x251a0b5]        # 0x182b2ad38
   180610c83:	48 c7 44 24 48 e6 02 	mov    QWORD PTR [rsp+0x48],0x2e6
   180610c8a:	00 00 
   180610c8c:	48 89 54 24 50       	mov    QWORD PTR [rsp+0x50],rdx
   180610c91:	48 8d 45 80          	lea    rax,[rbp-0x80]
   180610c95:	f2 0f 10 4c 24 50    	movsd  xmm1,QWORD PTR [rsp+0x50]
   180610c9b:	4c 8d 25 1e 9f 51 02 	lea    r12,[rip+0x2519f1e]        # 0x182b2abc0
   180610ca2:	4c 89 64 24 40       	mov    QWORD PTR [rsp+0x40],r12
   180610ca7:	48 8d 95 c0 08 00 00 	lea    rdx,[rbp+0x8c0]
   180610cae:	0f 10 44 24 40       	movups xmm0,XMMWORD PTR [rsp+0x40]
   180610cb3:	45 33 c9             	xor    r9d,r9d
   180610cb6:	48 89 9d c0 08 00 00 	mov    QWORD PTR [rbp+0x8c0],rbx
   180610cbd:	0f 28 d6             	movaps xmm2,xmm6
   180610cc0:	f2 0f 11 4d 90       	movsd  QWORD PTR [rbp-0x70],xmm1
   180610cc5:	48 8d 4d a0          	lea    rcx,[rbp-0x60]
   180610cc9:	0f 29 45 80          	movaps XMMWORD PTR [rbp-0x80],xmm0
   180610ccd:	33 ff                	xor    edi,edi
   180610ccf:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180610cd4:	e8 97 c5 06 00       	call   0x18067d270
   180610cd9:	f3 0f 10 15 ab b0 51 	movss  xmm2,DWORD PTR [rip+0x251b0ab]        # 0x182b2bd8c
   180610ce0:	02 
   180610ce1:	4c 8d 4c 24 60       	lea    r9,[rsp+0x60]
   180610ce6:	f3 0f 10 0d 66 24 4d 	movss  xmm1,DWORD PTR [rip+0x24d2466]        # 0x182ae3154
   180610ced:	02 
   180610cee:	48 8d 4d a0          	lea    rcx,[rbp-0x60]
   180610cf2:	e8 29 7e 08 00       	call   0x180698b20
   180610cf7:	48 8b 86 d0 0e 00 00 	mov    rax,QWORD PTR [rsi+0xed0]
   180610cfe:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
   180610d02:	48 85 c0             	test   rax,rax
   180610d05:	45 8b c7             	mov    r8d,r15d
   180610d08:	48 8d 48 48          	lea    rcx,[rax+0x48]
   180610d0c:	48 0f 44 cf          	cmove  rcx,rdi
   180610d10:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180610d13:	ff 50 60             	call   QWORD PTR [rax+0x60]
   180610d16:	44 8b f0             	mov    r14d,eax
   180610d19:	48 8d 4d a0          	lea    rcx,[rbp-0x60]
   180610d1d:	e8 2e b9 fc ff       	call   0x1805dc650
   180610d22:	e9 96 05 00 00       	jmp    0x1806112bd
   180610d27:	48 8b 05 6a df 5e 03 	mov    rax,QWORD PTR [rip+0x35edf6a]        # 0x183bfec98
   180610d2e:	48 8b cf             	mov    rcx,rdi
   180610d31:	48 8b 50 58          	mov    rdx,QWORD PTR [rax+0x58]
   180610d35:	48 85 d2             	test   rdx,rdx
   180610d38:	48 0f 45 ca          	cmovne rcx,rdx
   180610d3c:	48 8d 15 f1 c1 3d 02 	lea    rdx,[rip+0x23dc1f1]        # 0x1829ecf34
   180610d43:	ff 15 9f 66 3b 02    	call   QWORD PTR [rip+0x23b669f]        # 0x1829c73e8
   180610d49:	85 c0                	test   eax,eax
   180610d4b:	0f 85 6e 01 00 00    	jne    0x180610ebf
   180610d51:	48 8d 05 68 9e 51 02 	lea    rax,[rip+0x2519e68]        # 0x182b2abc0
   180610d58:	48 c7 44 24 48 ec 02 	mov    QWORD PTR [rsp+0x48],0x2ec
   180610d5f:	00 00 
   180610d61:	48 89 44 24 40       	mov    QWORD PTR [rsp+0x40],rax
   180610d66:	48 8d 15 cb 9f 51 02 	lea    rdx,[rip+0x2519fcb]        # 0x182b2ad38
   180610d6d:	0f 10 44 24 40       	movups xmm0,XMMWORD PTR [rsp+0x40]
   180610d72:	48 89 54 24 50       	mov    QWORD PTR [rsp+0x50],rdx
   180610d77:	48 8d 44 24 60       	lea    rax,[rsp+0x60]
   180610d7c:	f2 0f 10 4c 24 50    	movsd  xmm1,QWORD PTR [rsp+0x50]
   180610d82:	48 8d 95 c0 08 00 00 	lea    rdx,[rbp+0x8c0]
   180610d89:	45 33 c9             	xor    r9d,r9d
   180610d8c:	0f 29 44 24 60       	movaps XMMWORD PTR [rsp+0x60],xmm0
   180610d91:	0f 28 d6             	movaps xmm2,xmm6
   180610d94:	48 89 9d c0 08 00 00 	mov    QWORD PTR [rbp+0x8c0],rbx
   180610d9b:	48 8d 4d a0          	lea    rcx,[rbp-0x60]
   180610d9f:	f2 0f 11 4c 24 70    	movsd  QWORD PTR [rsp+0x70],xmm1
   180610da5:	33 ff                	xor    edi,edi
   180610da7:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180610dac:	e8 bf c4 06 00       	call   0x18067d270
   180610db1:	48 8d 54 24 60       	lea    rdx,[rsp+0x60]
   180610db6:	49 8b cc             	mov    rcx,r12
   180610db9:	e8 82 45 9f 01       	call   0x182005340
   180610dbe:	48 8b ce             	mov    rcx,rsi
   180610dc1:	e8 ca 86 82 00       	call   0x180e39490
   180610dc6:	f3 0f 10 74 24 60    	movss  xmm6,DWORD PTR [rsp+0x60]
   180610dcc:	f3 44 0f 10 44 24 64 	movss  xmm8,DWORD PTR [rsp+0x64]
   180610dd3:	f3 44 0f 10 4c 24 68 	movss  xmm9,DWORD PTR [rsp+0x68]
   180610dda:	f3 0f 5c 30          	subss  xmm6,DWORD PTR [rax]
   180610dde:	f3 44 0f 5c 40 04    	subss  xmm8,DWORD PTR [rax+0x4]
   180610de4:	f3 44 0f 5c 48 08    	subss  xmm9,DWORD PTR [rax+0x8]
   180610dea:	0f 28 c6             	movaps xmm0,xmm6
   180610ded:	0f 28 ce             	movaps xmm1,xmm6
   180610df0:	41 0f 14 c0          	unpcklps xmm0,xmm8
   180610df4:	f2 0f 11 45 80       	movsd  QWORD PTR [rbp-0x80],xmm0
   180610df9:	41 0f 28 d1          	movaps xmm2,xmm9
   180610dfd:	41 0f 28 c0          	movaps xmm0,xmm8
   180610e01:	f3 41 0f 59 d1       	mulss  xmm2,xmm9
   180610e06:	f3 41 0f 59 c0       	mulss  xmm0,xmm8
   180610e0b:	f3 0f 59 ce          	mulss  xmm1,xmm6
   180610e0f:	f3 0f 58 d0          	addss  xmm2,xmm0
   180610e13:	f3 44 0f 11 4d 88    	movss  DWORD PTR [rbp-0x78],xmm9
   180610e19:	0f 57 c0             	xorps  xmm0,xmm0
   180610e1c:	f3 0f 58 d1          	addss  xmm2,xmm1
   180610e20:	0f 2e c2             	ucomiss xmm0,xmm2
   180610e23:	77 09                	ja     0x180610e2e
   180610e25:	0f 57 c0             	xorps  xmm0,xmm0
   180610e28:	f3 0f 51 c2          	sqrtss xmm0,xmm2
   180610e2c:	eb 08                	jmp    0x180610e36
   180610e2e:	0f 28 c2             	movaps xmm0,xmm2
   180610e31:	e8 52 ee 2e 02       	call   0x1828ffc88
   180610e36:	f3 0f 10 0d 5e a7 3e 	movss  xmm1,DWORD PTR [rip+0x23ea75e]        # 0x1829fb59c
   180610e3d:	02 
   180610e3e:	0f 2f c8             	comiss xmm1,xmm0
   180610e41:	77 37                	ja     0x180610e7a
   180610e43:	0f 2f 05 56 a8 3e 02 	comiss xmm0,DWORD PTR [rip+0x23ea856]        # 0x1829fb6a0
   180610e4a:	77 2e                	ja     0x180610e7a
   180610e4c:	f3 0f 10 0d b0 a7 3e 	movss  xmm1,DWORD PTR [rip+0x23ea7b0]        # 0x1829fb604
   180610e53:	02 
   180610e54:	f3 0f 5e c8          	divss  xmm1,xmm0
   180610e58:	0f 28 c1             	movaps xmm0,xmm1
   180610e5b:	f3 0f 59 f1          	mulss  xmm6,xmm1
   180610e5f:	f3 41 0f 59 c0       	mulss  xmm0,xmm8
   180610e64:	f3 41 0f 59 c9       	mulss  xmm1,xmm9
   180610e69:	f3 0f 11 45 84       	movss  DWORD PTR [rbp-0x7c],xmm0
   180610e6e:	f3 0f 11 75 80       	movss  DWORD PTR [rbp-0x80],xmm6
   180610e73:	f3 0f 11 4d 88       	movss  DWORD PTR [rbp-0x78],xmm1
   180610e78:	eb 19                	jmp    0x180610e93
   180610e7a:	0f 2e c7             	ucomiss xmm0,xmm7
   180610e7d:	7a 0b                	jp     0x180610e8a
   180610e7f:	75 09                	jne    0x180610e8a
   180610e81:	48 89 7d 80          	mov    QWORD PTR [rbp-0x80],rdi
   180610e85:	89 7d 88             	mov    DWORD PTR [rbp-0x78],edi
   180610e88:	eb 09                	jmp    0x180610e93
   180610e8a:	48 8d 4d 80          	lea    rcx,[rbp-0x80]
   180610e8e:	e8 0d 3f fe 01       	call   0x1825f4da0
   180610e93:	f3 0f 10 1d b9 22 4d 	movss  xmm3,DWORD PTR [rip+0x24d22b9]        # 0x182ae3154
   180610e9a:	02 
   180610e9b:	48 8d 55 80          	lea    rdx,[rbp-0x80]
   180610e9f:	f3 0f 10 15 e5 ae 51 	movss  xmm2,DWORD PTR [rip+0x251aee5]        # 0x182b2bd8c
   180610ea6:	02 
   180610ea7:	48 8d 4d a0          	lea    rcx,[rbp-0x60]
   180610eab:	48 89 7c 24 28       	mov    QWORD PTR [rsp+0x28],rdi
   180610eb0:	c6 44 24 20 01       	mov    BYTE PTR [rsp+0x20],0x1
   180610eb5:	e8 f6 7a 08 00       	call   0x1806989b0
   180610eba:	e9 03 fa ff ff       	jmp    0x1806108c2
   180610ebf:	48 8b 05 d2 dd 5e 03 	mov    rax,QWORD PTR [rip+0x35eddd2]        # 0x183bfec98
   180610ec6:	48 8b cf             	mov    rcx,rdi
   180610ec9:	48 8b 50 58          	mov    rdx,QWORD PTR [rax+0x58]
   180610ecd:	48 85 d2             	test   rdx,rdx
   180610ed0:	48 0f 45 ca          	cmovne rcx,rdx
   180610ed4:	48 8d 15 c1 9e 51 02 	lea    rdx,[rip+0x2519ec1]        # 0x182b2ad9c
   180610edb:	ff 15 07 65 3b 02    	call   QWORD PTR [rip+0x23b6507]        # 0x1829c73e8
   180610ee1:	85 c0                	test   eax,eax
   180610ee3:	75 67                	jne    0x180610f4c
   180610ee5:	48 8b 86 d0 0e 00 00 	mov    rax,QWORD PTR [rsi+0xed0]
   180610eec:	4c 8d 25 cd 9c 51 02 	lea    r12,[rip+0x2519ccd]        # 0x182b2abc0
   180610ef3:	48 85 c0             	test   rax,rax
   180610ef6:	48 c7 44 24 48 f2 02 	mov    QWORD PTR [rsp+0x48],0x2f2
   180610efd:	00 00 
   180610eff:	bf 00 00 00 00       	mov    edi,0x0
   180610f04:	4c 89 64 24 40       	mov    QWORD PTR [rsp+0x40],r12
   180610f09:	0f 10 44 24 40       	movups xmm0,XMMWORD PTR [rsp+0x40]
   180610f0e:	48 8d 48 48          	lea    rcx,[rax+0x48]
   180610f12:	41 8b d6             	mov    edx,r14d
   180610f15:	48 0f 44 cf          	cmove  rcx,rdi
   180610f19:	48 8d 1d 18 9e 51 02 	lea    rbx,[rip+0x2519e18]        # 0x182b2ad38
   180610f20:	48 89 5c 24 50       	mov    QWORD PTR [rsp+0x50],rbx
   180610f25:	4c 8d 4c 24 60       	lea    r9,[rsp+0x60]
   180610f2a:	f2 0f 10 4c 24 50    	movsd  xmm1,QWORD PTR [rsp+0x50]
   180610f30:	45 33 c0             	xor    r8d,r8d
   180610f33:	0f 29 44 24 60       	movaps XMMWORD PTR [rsp+0x60],xmm0
   180610f38:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180610f3b:	f2 0f 11 4c 24 70    	movsd  QWORD PTR [rsp+0x70],xmm1
   180610f41:	ff 50 68             	call   QWORD PTR [rax+0x68]
   180610f44:	44 8b f0             	mov    r14d,eax
   180610f47:	e9 78 03 00 00       	jmp    0x1806112c4
   180610f4c:	48 8b 05 45 dd 5e 03 	mov    rax,QWORD PTR [rip+0x35edd45]        # 0x183bfec98
   180610f53:	48 8b cf             	mov    rcx,rdi
   180610f56:	48 8b 50 58          	mov    rdx,QWORD PTR [rax+0x58]
   180610f5a:	48 85 d2             	test   rdx,rdx
   180610f5d:	48 0f 45 ca          	cmovne rcx,rdx
   180610f61:	48 8d 15 40 9e 51 02 	lea    rdx,[rip+0x2519e40]        # 0x182b2ada8
   180610f68:	ff 15 7a 64 3b 02    	call   QWORD PTR [rip+0x23b647a]        # 0x1829c73e8
   180610f6e:	85 c0                	test   eax,eax
   180610f70:	75 78                	jne    0x180610fea
   180610f72:	f3 0f 10 15 42 a7 3e 	movss  xmm2,DWORD PTR [rip+0x23ea742]        # 0x1829fb6bc
   180610f79:	02 
   180610f7a:	48 8d 15 b7 9d 51 02 	lea    rdx,[rip+0x2519db7]        # 0x182b2ad38
   180610f81:	48 89 54 24 50       	mov    QWORD PTR [rsp+0x50],rdx
   180610f86:	48 8d 44 24 60       	lea    rax,[rsp+0x60]
   180610f8b:	f2 0f 10 4c 24 50    	movsd  xmm1,QWORD PTR [rsp+0x50]
   180610f91:	4c 8d 25 28 9c 51 02 	lea    r12,[rip+0x2519c28]        # 0x182b2abc0
   180610f98:	4c 89 64 24 40       	mov    QWORD PTR [rsp+0x40],r12
   180610f9d:	48 8d 95 c0 08 00 00 	lea    rdx,[rbp+0x8c0]
   180610fa4:	48 c7 44 24 48 f6 02 	mov    QWORD PTR [rsp+0x48],0x2f6
   180610fab:	00 00 
   180610fad:	48 8d 4d a0          	lea    rcx,[rbp-0x60]
   180610fb1:	0f 10 44 24 40       	movups xmm0,XMMWORD PTR [rsp+0x40]
   180610fb6:	45 33 c9             	xor    r9d,r9d
   180610fb9:	48 89 9d c0 08 00 00 	mov    QWORD PTR [rbp+0x8c0],rbx
   180610fc0:	33 ff                	xor    edi,edi
   180610fc2:	f2 0f 11 4c 24 70    	movsd  QWORD PTR [rsp+0x70],xmm1
   180610fc8:	0f 29 44 24 60       	movaps XMMWORD PTR [rsp+0x60],xmm0
   180610fcd:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180610fd2:	e8 99 c2 06 00       	call   0x18067d270
   180610fd7:	45 33 c0             	xor    r8d,r8d
   180610fda:	48 8d 4d a0          	lea    rcx,[rbp-0x60]
   180610fde:	33 d2                	xor    edx,edx
   180610fe0:	e8 0b 78 08 00       	call   0x1806987f0
   180610fe5:	e9 0d fd ff ff       	jmp    0x180610cf7
   180610fea:	48 8b 05 a7 dc 5e 03 	mov    rax,QWORD PTR [rip+0x35edca7]        # 0x183bfec98
   180610ff1:	48 8b cf             	mov    rcx,rdi
   180610ff4:	48 8b 50 58          	mov    rdx,QWORD PTR [rax+0x58]
   180610ff8:	48 85 d2             	test   rdx,rdx
   180610ffb:	48 0f 45 ca          	cmovne rcx,rdx
   180610fff:	48 8d 15 aa 9d 51 02 	lea    rdx,[rip+0x2519daa]        # 0x182b2adb0
   180611006:	ff 15 dc 63 3b 02    	call   QWORD PTR [rip+0x23b63dc]        # 0x1829c73e8
   18061100c:	85 c0                	test   eax,eax
   18061100e:	0f 85 75 01 00 00    	jne    0x180611189
   180611014:	48 8d 8d d8 08 00 00 	lea    rcx,[rbp+0x8d8]
   18061101b:	e8 10 2c fe 01       	call   0x1825f3c30
   180611020:	48 8d 55 80          	lea    rdx,[rbp-0x80]
   180611024:	48 8b c8             	mov    rcx,rax
   180611027:	e8 e4 8f c9 ff       	call   0x1802aa010
   18061102c:	f3 0f 10 15 54 ad 51 	movss  xmm2,DWORD PTR [rip+0x251ad54]        # 0x182b2bd88
   180611033:	02 
   180611034:	48 8d 95 c0 08 00 00 	lea    rdx,[rbp+0x8c0]
   18061103b:	48 8b c8             	mov    rcx,rax
   18061103e:	e8 7d d0 fc ff       	call   0x1805de0c0
   180611043:	33 c0                	xor    eax,eax
   180611045:	48 8d 4c 24 40       	lea    rcx,[rsp+0x40]
   18061104a:	45 8b c6             	mov    r8d,r14d
   18061104d:	48 89 44 24 48       	mov    QWORD PTR [rsp+0x48],rax
   180611052:	33 d2                	xor    edx,edx
   180611054:	48 89 44 24 50       	mov    QWORD PTR [rsp+0x50],rax
   180611059:	89 44 24 40          	mov    DWORD PTR [rsp+0x40],eax
   18061105d:	e8 de b7 fe ff       	call   0x1805fc840
   180611062:	48 8b 7c 24 48       	mov    rdi,QWORD PTR [rsp+0x48]
   180611067:	48 8d 54 24 60       	lea    rdx,[rsp+0x60]
   18061106c:	49 8b cc             	mov    rcx,r12
   18061106f:	e8 cc 42 9f 01       	call   0x182005340
   180611074:	f2 0f 10 44 24 60    	movsd  xmm0,QWORD PTR [rsp+0x60]
   18061107a:	48 8d 55 80          	lea    rdx,[rbp-0x80]
   18061107e:	8b 44 24 68          	mov    eax,DWORD PTR [rsp+0x68]
   180611082:	48 8b cf             	mov    rcx,rdi
   180611085:	f2 0f 11 45 80       	movsd  QWORD PTR [rbp-0x80],xmm0
   18061108a:	89 45 88             	mov    DWORD PTR [rbp-0x78],eax
   18061108d:	e8 3e 09 a2 01       	call   0x1820319d0
   180611092:	48 8b 7c 24 48       	mov    rdi,QWORD PTR [rsp+0x48]
   180611097:	48 8d 54 24 60       	lea    rdx,[rsp+0x60]
   18061109c:	49 8b cc             	mov    rcx,r12
   18061109f:	e8 9c 42 9f 01       	call   0x182005340
   1806110a4:	f3 0f 10 85 c0 08 00 	movss  xmm0,DWORD PTR [rbp+0x8c0]
   1806110ab:	00 
   1806110ac:	48 8d 55 80          	lea    rdx,[rbp-0x80]
   1806110b0:	f3 0f 10 8d c4 08 00 	movss  xmm1,DWORD PTR [rbp+0x8c4]
   1806110b7:	00 
   1806110b8:	48 8d 4f 48          	lea    rcx,[rdi+0x48]
   1806110bc:	f3 0f 58 44 24 60    	addss  xmm0,DWORD PTR [rsp+0x60]
   1806110c2:	f3 0f 58 4c 24 64    	addss  xmm1,DWORD PTR [rsp+0x64]
   1806110c8:	f3 0f 10 54 24 68    	movss  xmm2,DWORD PTR [rsp+0x68]
   1806110ce:	f3 0f 58 d7          	addss  xmm2,xmm7
   1806110d2:	0f 14 c1             	unpcklps xmm0,xmm1
   1806110d5:	f2 0f 11 45 80       	movsd  QWORD PTR [rbp-0x80],xmm0
   1806110da:	f3 0f 11 55 88       	movss  DWORD PTR [rbp-0x78],xmm2
   1806110df:	e8 ec 08 a2 01       	call   0x1820319d0
   1806110e4:	48 8d 15 4d 9c 51 02 	lea    rdx,[rip+0x2519c4d]        # 0x182b2ad38
   1806110eb:	48 c7 44 24 68 03 03 	mov    QWORD PTR [rsp+0x68],0x303
   1806110f2:	00 00 
   1806110f4:	48 89 54 24 70       	mov    QWORD PTR [rsp+0x70],rdx
   1806110f9:	48 8d 45 80          	lea    rax,[rbp-0x80]
   1806110fd:	f2 0f 10 4c 24 70    	movsd  xmm1,QWORD PTR [rsp+0x70]
   180611103:	4c 8d 25 b6 9a 51 02 	lea    r12,[rip+0x2519ab6]        # 0x182b2abc0
   18061110a:	4c 89 64 24 60       	mov    QWORD PTR [rsp+0x60],r12
   18061110f:	48 8d 95 c0 08 00 00 	lea    rdx,[rbp+0x8c0]
   180611116:	0f 10 44 24 60       	movups xmm0,XMMWORD PTR [rsp+0x60]
   18061111b:	45 33 c9             	xor    r9d,r9d
   18061111e:	48 89 9d c0 08 00 00 	mov    QWORD PTR [rbp+0x8c0],rbx
   180611125:	0f 28 d6             	movaps xmm2,xmm6
   180611128:	f2 0f 11 4d 90       	movsd  QWORD PTR [rbp-0x70],xmm1
   18061112d:	48 8d 4d a0          	lea    rcx,[rbp-0x60]
   180611131:	0f 29 45 80          	movaps XMMWORD PTR [rbp-0x80],xmm0
   180611135:	33 ff                	xor    edi,edi
   180611137:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   18061113c:	e8 2f c1 06 00       	call   0x18067d270
   180611141:	48 8d 54 24 40       	lea    rdx,[rsp+0x40]
   180611146:	48 8d 4d a0          	lea    rcx,[rbp-0x60]
   18061114a:	e8 b1 6c 08 00       	call   0x180697e00
   18061114f:	48 8b 86 d0 0e 00 00 	mov    rax,QWORD PTR [rsi+0xed0]
   180611156:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
   18061115a:	48 85 c0             	test   rax,rax
   18061115d:	45 8b c7             	mov    r8d,r15d
   180611160:	48 8d 48 48          	lea    rcx,[rax+0x48]
   180611164:	48 0f 44 cf          	cmove  rcx,rdi
   180611168:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18061116b:	ff 50 60             	call   QWORD PTR [rax+0x60]
   18061116e:	48 8d 4d a0          	lea    rcx,[rbp-0x60]
   180611172:	44 8b f0             	mov    r14d,eax
   180611175:	e8 d6 b4 fc ff       	call   0x1805dc650
   18061117a:	48 8d 4c 24 40       	lea    rcx,[rsp+0x40]
   18061117f:	e8 bc ad fc ff       	call   0x1805dbf40
   180611184:	e9 34 01 00 00       	jmp    0x1806112bd
   180611189:	48 8b 05 08 db 5e 03 	mov    rax,QWORD PTR [rip+0x35edb08]        # 0x183bfec98
   180611190:	48 8b cf             	mov    rcx,rdi
   180611193:	48 8b 50 58          	mov    rdx,QWORD PTR [rax+0x58]
   180611197:	48 85 d2             	test   rdx,rdx
   18061119a:	48 0f 45 ca          	cmovne rcx,rdx
   18061119e:	48 8d 15 13 9c 51 02 	lea    rdx,[rip+0x2519c13]        # 0x182b2adb8
   1806111a5:	ff 15 3d 62 3b 02    	call   QWORD PTR [rip+0x23b623d]        # 0x1829c73e8
   1806111ab:	85 c0                	test   eax,eax
   1806111ad:	0f 85 b3 00 00 00    	jne    0x180611266
   1806111b3:	48 8d 05 7e 9b 51 02 	lea    rax,[rip+0x2519b7e]        # 0x182b2ad38
   1806111ba:	48 c7 44 24 48 09 03 	mov    QWORD PTR [rsp+0x48],0x309
   1806111c1:	00 00 
   1806111c3:	48 89 44 24 50       	mov    QWORD PTR [rsp+0x50],rax
   1806111c8:	4c 8d 25 f1 99 51 02 	lea    r12,[rip+0x25199f1]        # 0x182b2abc0
   1806111cf:	f2 0f 10 4c 24 50    	movsd  xmm1,QWORD PTR [rsp+0x50]
   1806111d5:	48 8d 54 24 60       	lea    rdx,[rsp+0x60]
   1806111da:	4c 89 64 24 40       	mov    QWORD PTR [rsp+0x40],r12
   1806111df:	48 8d 4d a0          	lea    rcx,[rbp-0x60]
   1806111e3:	0f 10 44 24 40       	movups xmm0,XMMWORD PTR [rsp+0x40]
   1806111e8:	33 ff                	xor    edi,edi
   1806111ea:	f2 0f 11 4c 24 70    	movsd  QWORD PTR [rsp+0x70],xmm1
   1806111f0:	0f 29 44 24 60       	movaps XMMWORD PTR [rsp+0x60],xmm0
   1806111f5:	e8 a6 80 fc ff       	call   0x1805d92a0
   1806111fa:	48 8b 86 d0 0e 00 00 	mov    rax,QWORD PTR [rsi+0xed0]
   180611201:	48 8d 15 30 9b 51 02 	lea    rdx,[rip+0x2519b30]        # 0x182b2ad38
   180611208:	48 85 c0             	test   rax,rax
   18061120b:	48 89 54 24 50       	mov    QWORD PTR [rsp+0x50],rdx
   180611210:	f2 0f 10 4c 24 50    	movsd  xmm1,QWORD PTR [rsp+0x50]
   180611216:	4c 8d 4c 24 60       	lea    r9,[rsp+0x60]
   18061121b:	48 c7 44 24 48 0a 03 	mov    QWORD PTR [rsp+0x48],0x30a
   180611222:	00 00 
   180611224:	4c 8d 85 c0 08 00 00 	lea    r8,[rbp+0x8c0]
   18061122b:	48 8d 48 48          	lea    rcx,[rax+0x48]
   18061122f:	4c 89 64 24 40       	mov    QWORD PTR [rsp+0x40],r12
   180611234:	0f 10 44 24 40       	movups xmm0,XMMWORD PTR [rsp+0x40]
   180611239:	48 0f 44 cf          	cmove  rcx,rdi
   18061123d:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
   180611241:	f2 0f 11 4c 24 70    	movsd  QWORD PTR [rsp+0x70],xmm1
   180611247:	0f 29 44 24 60       	movaps XMMWORD PTR [rsp+0x60],xmm0
   18061124c:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18061124f:	48 89 9d c0 08 00 00 	mov    QWORD PTR [rbp+0x8c0],rbx
   180611256:	ff 50 48             	call   QWORD PTR [rax+0x48]
   180611259:	84 c0                	test   al,al
   18061125b:	0f 84 b8 fa ff ff    	je     0x180610d19
   180611261:	e9 91 fa ff ff       	jmp    0x180610cf7
   180611266:	48 8b 05 2b da 5e 03 	mov    rax,QWORD PTR [rip+0x35eda2b]        # 0x183bfec98
   18061126d:	48 8b 48 58          	mov    rcx,QWORD PTR [rax+0x58]
   180611271:	48 85 c9             	test   rcx,rcx
   180611274:	48 0f 45 f9          	cmovne rdi,rcx
   180611278:	48 8d 0d 41 9b 51 02 	lea    rcx,[rip+0x2519b41]        # 0x182b2adc0
   18061127f:	48 8b d7             	mov    rdx,rdi
   180611282:	ff 15 d0 60 3b 02    	call   QWORD PTR [rip+0x23b60d0]        # 0x1829c7358
   180611288:	33 ff                	xor    edi,edi
   18061128a:	eb 3e                	jmp    0x1806112ca
   18061128c:	48 8b 86 d0 0e 00 00 	mov    rax,QWORD PTR [rsi+0xed0]
   180611293:	48 8d 95 f0 03 00 00 	lea    rdx,[rbp+0x3f0]
   18061129a:	48 85 c0             	test   rax,rax
   18061129d:	bf 00 00 00 00       	mov    edi,0x0
   1806112a2:	45 8b c7             	mov    r8d,r15d
   1806112a5:	48 8d 48 48          	lea    rcx,[rax+0x48]
   1806112a9:	48 0f 44 cf          	cmove  rcx,rdi
   1806112ad:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1806112b0:	ff 50 60             	call   QWORD PTR [rax+0x60]
   1806112b3:	44 8b f0             	mov    r14d,eax
   1806112b6:	4c 8d 25 03 99 51 02 	lea    r12,[rip+0x2519903]        # 0x182b2abc0
   1806112bd:	48 8d 1d 74 9a 51 02 	lea    rbx,[rip+0x2519a74]        # 0x182b2ad38
   1806112c4:	41 83 fe 02          	cmp    r14d,0x2
   1806112c8:	75 4f                	jne    0x180611319
   1806112ca:	48 8d 05 ef 98 51 02 	lea    rax,[rip+0x25198ef]        # 0x182b2abc0
   1806112d1:	48 c7 44 24 48 1b 03 	mov    QWORD PTR [rsp+0x48],0x31b
   1806112d8:	00 00 
   1806112da:	48 89 44 24 40       	mov    QWORD PTR [rsp+0x40],rax
   1806112df:	4c 8d 44 24 60       	lea    r8,[rsp+0x60]
   1806112e4:	0f 10 44 24 40       	movups xmm0,XMMWORD PTR [rsp+0x40]
   1806112e9:	48 8d 05 48 9a 51 02 	lea    rax,[rip+0x2519a48]        # 0x182b2ad38
   1806112f0:	ba 08 00 00 00       	mov    edx,0x8
   1806112f5:	48 89 44 24 50       	mov    QWORD PTR [rsp+0x50],rax
   1806112fa:	48 8b ce             	mov    rcx,rsi
   1806112fd:	f2 0f 10 4c 24 50    	movsd  xmm1,QWORD PTR [rsp+0x50]
   180611303:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   180611306:	0f 29 44 24 60       	movaps XMMWORD PTR [rsp+0x60],xmm0
   18061130b:	f2 0f 11 4c 24 70    	movsd  QWORD PTR [rsp+0x70],xmm1
   180611311:	ff 90 68 0d 00 00    	call   QWORD PTR [rax+0xd68]
   180611317:	eb 5c                	jmp    0x180611375
   180611319:	48 8d 95 c0 08 00 00 	lea    rdx,[rbp+0x8c0]
   180611320:	48 c7 44 24 48 1f 03 	mov    QWORD PTR [rsp+0x48],0x31f
   180611327:	00 00 
   180611329:	48 8d 8e 08 0e 00 00 	lea    rcx,[rsi+0xe08]
   180611330:	4c 89 64 24 40       	mov    QWORD PTR [rsp+0x40],r12
   180611335:	48 89 5c 24 50       	mov    QWORD PTR [rsp+0x50],rbx
   18061133a:	e8 a1 1d 0e 00       	call   0x1806f30e0
   18061133f:	8b 15 af db 5e 03    	mov    edx,DWORD PTR [rip+0x35edbaf]        # 0x183bfeef4
   180611345:	48 8b ce             	mov    rcx,rsi
   180611348:	e8 63 93 fe ff       	call   0x1805fa6b0
   18061134d:	84 c0                	test   al,al
   18061134f:	75 24                	jne    0x180611375
   180611351:	0f 10 44 24 40       	movups xmm0,XMMWORD PTR [rsp+0x40]
   180611356:	c7 86 54 0e 00 00 03 	mov    DWORD PTR [rsi+0xe54],0x3
   18061135d:	00 00 00 
   180611360:	f2 0f 10 4c 24 50    	movsd  xmm1,QWORD PTR [rsp+0x50]
   180611366:	0f 11 86 a0 0e 00 00 	movups XMMWORD PTR [rsi+0xea0],xmm0
   18061136d:	f2 0f 11 8e b0 0e 00 	movsd  QWORD PTR [rsi+0xeb0],xmm1
   180611374:	00 
   180611375:	8b 85 0c 08 00 00    	mov    eax,DWORD PTR [rbp+0x80c]
   18061137b:	44 0f 28 8c 24 40 09 	movaps xmm9,XMMWORD PTR [rsp+0x940]
   180611382:	00 00 
   180611384:	44 0f 28 84 24 50 09 	movaps xmm8,XMMWORD PTR [rsp+0x950]
   18061138b:	00 00 
   18061138d:	0f 28 bc 24 60 09 00 	movaps xmm7,XMMWORD PTR [rsp+0x960]
   180611394:	00 
   180611395:	0f 28 b4 24 70 09 00 	movaps xmm6,XMMWORD PTR [rsp+0x970]
   18061139c:	00 
   18061139d:	4c 8b bc 24 80 09 00 	mov    r15,QWORD PTR [rsp+0x980]
   1806113a4:	00 
   1806113a5:	4c 8b b4 24 88 09 00 	mov    r14,QWORD PTR [rsp+0x988]
   1806113ac:	00 
   1806113ad:	4c 8b a4 24 90 09 00 	mov    r12,QWORD PTR [rsp+0x990]
   1806113b4:	00 
   1806113b5:	48 8b 95 00 08 00 00 	mov    rdx,QWORD PTR [rbp+0x800]
   1806113bc:	89 bd f8 07 00 00    	mov    DWORD PTR [rbp+0x7f8],edi
   1806113c2:	a9 00 00 00 c0       	test   eax,0xc0000000
   1806113c7:	75 54                	jne    0x18061141d
   1806113c9:	48 85 d2             	test   rdx,rdx
   1806113cc:	74 20                	je     0x1806113ee
   1806113ce:	48 8b 05 43 61 3b 02 	mov    rax,QWORD PTR [rip+0x23b6143]        # 0x1829c7518
   1806113d5:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1806113d8:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1806113db:	ff 50 18             	call   QWORD PTR [rax+0x18]
   1806113de:	8b 85 0c 08 00 00    	mov    eax,DWORD PTR [rbp+0x80c]
   1806113e4:	48 8b d7             	mov    rdx,rdi
   1806113e7:	48 89 95 00 08 00 00 	mov    QWORD PTR [rbp+0x800],rdx
   1806113ee:	89 bd 08 08 00 00    	mov    DWORD PTR [rbp+0x808],edi
   1806113f4:	a9 00 00 00 c0       	test   eax,0xc0000000
   1806113f9:	75 22                	jne    0x18061141d
   1806113fb:	48 85 d2             	test   rdx,rdx
   1806113fe:	74 17                	je     0x180611417
   180611400:	48 8b 05 11 61 3b 02 	mov    rax,QWORD PTR [rip+0x23b6111]        # 0x1829c7518
   180611407:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   18061140a:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18061140d:	ff 50 18             	call   QWORD PTR [rax+0x18]
   180611410:	48 89 bd 00 08 00 00 	mov    QWORD PTR [rbp+0x800],rdi
   180611417:	89 bd 08 08 00 00    	mov    DWORD PTR [rbp+0x808],edi
   18061141d:	48 8d 8d 58 06 00 00 	lea    rcx,[rbp+0x658]
   180611424:	e8 67 db 06 00       	call   0x18067ef90
   180611429:	48 8d 8d f0 03 00 00 	lea    rcx,[rbp+0x3f0]
   180611430:	e8 4b db 06 00       	call   0x18067ef80
   180611435:	48 8b bc 24 c8 09 00 	mov    rdi,QWORD PTR [rsp+0x9c8]
   18061143c:	00 
   18061143d:	48 81 c4 98 09 00 00 	add    rsp,0x998
   180611444:	41 5d                	pop    r13
   180611446:	5e                   	pop    rsi
   180611447:	5b                   	pop    rbx
   180611448:	5d                   	pop    rbp
   180611449:	c3                   	ret
