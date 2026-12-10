
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082f4a0 <.text+0x82e4a0>:
   18082f4a0:	48 8b c4             	mov    rax,rsp
   18082f4a3:	55                   	push   rbp
   18082f4a4:	56                   	push   rsi
   18082f4a5:	48 8d 68 a1          	lea    rbp,[rax-0x5f]
   18082f4a9:	48 81 ec d8 00 00 00 	sub    rsp,0xd8

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082f4b0 <.text+0x82e4b0>:
   18082f4b0:	48 89 58 e8          	mov    QWORD PTR [rax-0x18],rbx
   18082f4b4:	48 8b f1             	mov    rsi,rcx
   18082f4b7:	48 8b 89 70 18 00 00 	mov    rcx,QWORD PTR [rcx+0x1870]
   18082f4be:	33 d2                	xor    edx,edx
   18082f4c0:	48 89 78 e0          	mov    QWORD PTR [rax-0x20],rdi
   18082f4c4:	4c 89 70 d0          	mov    QWORD PTR [rax-0x30],r14
   18082f4c8:	44 0f 29 40 98       	movaps XMMWORD PTR [rax-0x68],xmm8
   18082f4cd:	e8 8e fb 01 00       	call   0x18084f060
   18082f4d2:	48 8d 55 67          	lea    rdx,[rbp+0x67]
   18082f4d6:	48 8b ce             	mov    rcx,rsi
   18082f4d9:	e8 a2 d0 ca 01       	call   0x1824dc580
   18082f4de:	48 8b 05 1b 49 ff 02 	mov    rax,QWORD PTR [rip+0x2ff491b]        # 0x183823e00
   18082f4e5:	45 0f 57 c0          	xorps  xmm8,xmm8
   18082f4e9:	48 8b 0d 60 33 43 03 	mov    rcx,QWORD PTR [rip+0x3433360]        # 0x183c62850
   18082f4f0:	8b 40 44             	mov    eax,DWORD PTR [rax+0x44]
   18082f4f3:	03 45 67             	add    eax,DWORD PTR [rbp+0x67]
   18082f4f6:	99                   	cdq
   18082f4f7:	f7 79 58             	idiv   DWORD PTR [rcx+0x58]
   18082f4fa:	85 d2                	test   edx,edx
   18082f4fc:	0f 85 76 01 00 00    	jne    0x18082f678
   18082f502:	0f b6 9e 48 03 00 00 	movzx  ebx,BYTE PTR [rsi+0x348]
   18082f509:	48 8b ce             	mov    rcx,rsi
   18082f50c:	e8 6f 01 5f 00       	call   0x180e1f680
   18082f511:	3a 98 48 03 00 00    	cmp    bl,BYTE PTR [rax+0x348]
   18082f517:	74 1e                	je     0x18082f537
   18082f519:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   18082f51c:	48 8b ce             	mov    rcx,rsi
   18082f51f:	48 8b 98 48 03 00 00 	mov    rbx,QWORD PTR [rax+0x348]
   18082f526:	e8 55 01 5f 00       	call   0x180e1f680
   18082f52b:	48 8b ce             	mov    rcx,rsi
   18082f52e:	0f b6 90 48 03 00 00 	movzx  edx,BYTE PTR [rax+0x348]
   18082f535:	ff d3                	call   rbx
   18082f537:	48 8b 8e 70 18 00 00 	mov    rcx,QWORD PTR [rsi+0x1870]
   18082f53e:	e8 4d 82 fd ff       	call   0x180807790
   18082f543:	48 8b 8e 70 18 00 00 	mov    rcx,QWORD PTR [rsi+0x1870]
   18082f54a:	e8 e1 cc fc ff       	call   0x1807fc230
   18082f54f:	48 8b 8e 70 18 00 00 	mov    rcx,QWORD PTR [rsi+0x1870]
   18082f556:	48 8d 96 c0 17 00 00 	lea    rdx,[rsi+0x17c0]
   18082f55d:	e8 0e 01 01 00       	call   0x18083f670
   18082f562:	84 c0                	test   al,al
   18082f564:	0f 85 0e 01 00 00    	jne    0x18082f678
   18082f56a:	48 8b be 70 18 00 00 	mov    rdi,QWORD PTR [rsi+0x1870]
   18082f571:	38 87 a0 4b 00 00    	cmp    BYTE PTR [rdi+0x4ba0],al
   18082f577:	74 49                	je     0x18082f5c2
   18082f579:	48 8b 47 18          	mov    rax,QWORD PTR [rdi+0x18]
   18082f57d:	48 8d 4d 6f          	lea    rcx,[rbp+0x6f]
   18082f581:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
   18082f585:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   18082f588:	e8 93 ed 1d 00       	call   0x180a0e320
   18082f58d:	48 8b 87 98 4b 00 00 	mov    rax,QWORD PTR [rdi+0x4b98]
   18082f594:	48 8d 97 a4 4b 00 00 	lea    rdx,[rdi+0x4ba4]
   18082f59b:	48 8d 4d 77          	lea    rcx,[rbp+0x77]
   18082f59f:	f3 0f 10 50 0c       	movss  xmm2,DWORD PTR [rax+0xc]
   18082f5a4:	e8 d7 2a a2 ff       	call   0x180252080
   18082f5a9:	4c 8b c0             	mov    r8,rax
   18082f5ac:	48 8d 55 67          	lea    rdx,[rbp+0x67]
   18082f5b0:	48 8d 4d 6f          	lea    rcx,[rbp+0x6f]
   18082f5b4:	e8 07 44 a2 ff       	call   0x1802539c0
   18082f5b9:	80 38 ff             	cmp    BYTE PTR [rax],0xff
   18082f5bc:	0f 84 b6 00 00 00    	je     0x18082f678
   18082f5c2:	48 8b 87 98 4b 00 00 	mov    rax,QWORD PTR [rdi+0x4b98]
   18082f5c9:	f3 0f 10 90 c8 00 00 	movss  xmm2,DWORD PTR [rax+0xc8]
   18082f5d0:	00 
   18082f5d1:	41 0f 2e d0          	ucomiss xmm2,xmm8
   18082f5d5:	7a 06                	jp     0x18082f5dd
   18082f5d7:	0f 84 9b 00 00 00    	je     0x18082f678

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082f5dd <.text+0x82e5dd>:
   18082f5dd:	4c 89 bc 24 b0 00 00 	mov    QWORD PTR [rsp+0xb0],r15
   18082f5e4:	00 
   18082f5e5:	4c 8b 7f 18          	mov    r15,QWORD PTR [rdi+0x18]
   18082f5e9:	41 83 bf 70 13 00 00 	cmp    DWORD PTR [r15+0x1370],0x0
   18082f5f0:	00 
   18082f5f1:	74 7d                	je     0x18082f670
   18082f5f3:	48 8d 97 ec 4a 00 00 	lea    rdx,[rdi+0x4aec]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082f5fa <.text+0x82e5fa>:
   18082f5fa:	4c 89 a4 24 c0 00 00 	mov    QWORD PTR [rsp+0xc0],r12
   18082f601:	00 
   18082f602:	48 8d 4d 77          	lea    rcx,[rbp+0x77]
   18082f606:	e8 75 2a a2 ff       	call   0x180252080
   18082f60b:	49 8b 57 10          	mov    rdx,QWORD PTR [r15+0x10]
   18082f60f:	48 8d 4d 6f          	lea    rcx,[rbp+0x6f]
   18082f613:	48 8b d8             	mov    rbx,rax
   18082f616:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   18082f619:	e8 02 ed 1d 00       	call   0x180a0e320
   18082f61e:	4c 8d 45 6f          	lea    r8,[rbp+0x6f]
   18082f622:	48 8b cb             	mov    rcx,rbx
   18082f625:	48 8d 55 67          	lea    rdx,[rbp+0x67]
   18082f629:	e8 92 43 a2 ff       	call   0x1802539c0
   18082f62e:	80 38 00             	cmp    BYTE PTR [rax],0x0
   18082f631:	7f 35                	jg     0x18082f668
   18082f633:	48 8b cf             	mov    rcx,rdi
   18082f636:	e8 55 bd 01 00       	call   0x18084b390
   18082f63b:	84 c0                	test   al,al
   18082f63d:	75 08                	jne    0x18082f647
   18082f63f:	48 8b cf             	mov    rcx,rdi
   18082f642:	e8 39 04 02 00       	call   0x18084fa80
   18082f647:	48 8b 47 18          	mov    rax,QWORD PTR [rdi+0x18]
   18082f64b:	48 8d 4d 67          	lea    rcx,[rbp+0x67]
   18082f64f:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
   18082f653:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   18082f656:	e8 c5 ec 1d 00       	call   0x180a0e320
   18082f65b:	f3 0f 10 45 67       	movss  xmm0,DWORD PTR [rbp+0x67]
   18082f660:	f3 0f 11 87 ec 4a 00 	movss  DWORD PTR [rdi+0x4aec],xmm0
   18082f667:	00 
   18082f668:	4c 8b a4 24 c0 00 00 	mov    r12,QWORD PTR [rsp+0xc0]
   18082f66f:	00 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082f670 <.text+0x82e670>:
   18082f670:	4c 8b bc 24 b0 00 00 	mov    r15,QWORD PTR [rsp+0xb0]
   18082f677:	00 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082f678 <.text+0x82e678>:
   18082f678:	48 8b 8e 68 18 00 00 	mov    rcx,QWORD PTR [rsi+0x1868]
   18082f67f:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18082f682:	ff 90 30 05 00 00    	call   QWORD PTR [rax+0x530]
   18082f688:	84 c0                	test   al,al
   18082f68a:	0f 84 63 03 00 00    	je     0x18082f9f3
   18082f690:	48 8b ce             	mov    rcx,rsi
   18082f693:	e8 e8 f5 ff ff       	call   0x18082ec80
   18082f698:	84 c0                	test   al,al
   18082f69a:	0f 85 53 03 00 00    	jne    0x18082f9f3
   18082f6a0:	48 8b ce             	mov    rcx,rsi
   18082f6a3:	e8 88 0d 00 00       	call   0x180830430
   18082f6a8:	84 c0                	test   al,al
   18082f6aa:	0f 85 43 03 00 00    	jne    0x18082f9f3
   18082f6b0:	48 8b ce             	mov    rcx,rsi
   18082f6b3:	e8 58 0a 00 00       	call   0x180830110
   18082f6b8:	84 c0                	test   al,al
   18082f6ba:	0f 85 33 03 00 00    	jne    0x18082f9f3
   18082f6c0:	48 8b ce             	mov    rcx,rsi
   18082f6c3:	e8 48 18 00 00       	call   0x180830f10
   18082f6c8:	84 c0                	test   al,al
   18082f6ca:	0f 85 23 03 00 00    	jne    0x18082f9f3
   18082f6d0:	48 8b 05 b9 31 43 03 	mov    rax,QWORD PTR [rip+0x34331b9]        # 0x183c62890

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082f6d7 <.text+0x82e6d7>:
   18082f6d7:	0f 29 b4 24 a0 00 00 	movaps XMMWORD PTR [rsp+0xa0],xmm6
   18082f6de:	00 
   18082f6df:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   18082f6e3:	0f 85 af 01 00 00    	jne    0x18082f898
   18082f6e9:	48 8b be 70 18 00 00 	mov    rdi,QWORD PTR [rsi+0x1870]
   18082f6f0:	f3 0f 10 87 98 4a 00 	movss  xmm0,DWORD PTR [rdi+0x4a98]
   18082f6f7:	00 
   18082f6f8:	41 0f 2e c0          	ucomiss xmm0,xmm8
   18082f6fc:	7a 06                	jp     0x18082f704
   18082f6fe:	0f 84 94 01 00 00    	je     0x18082f898
   18082f704:	48 8b 87 90 4b 00 00 	mov    rax,QWORD PTR [rdi+0x4b90]
   18082f70b:	48 8b 4f 18          	mov    rcx,QWORD PTR [rdi+0x18]
   18082f70f:	48 8b 98 20 03 00 00 	mov    rbx,QWORD PTR [rax+0x320]
   18082f716:	e8 b5 4d 52 01       	call   0x181d544d0
   18082f71b:	66 0f 6e f0          	movd   xmm6,eax
   18082f71f:	48 8b 47 18          	mov    rax,QWORD PTR [rdi+0x18]
   18082f723:	0f 5b f6             	cvtdq2ps xmm6,xmm6
   18082f726:	48 8b 48 10          	mov    rcx,QWORD PTR [rax+0x10]
   18082f72a:	f3 0f 59 b3 ac 0c 00 	mulss  xmm6,DWORD PTR [rbx+0xcac]
   18082f731:	00 
   18082f732:	8b 49 38             	mov    ecx,DWORD PTR [rcx+0x38]
   18082f735:	e8 46 eb 1d 00       	call   0x180a0e280
   18082f73a:	48 8b 87 98 4b 00 00 	mov    rax,QWORD PTR [rdi+0x4b98]
   18082f741:	48 8d 55 67          	lea    rdx,[rbp+0x67]
   18082f745:	f3 0f 10 8f 98 4a 00 	movss  xmm1,DWORD PTR [rdi+0x4a98]
   18082f74c:	00 
   18082f74d:	48 8d 4d 6f          	lea    rcx,[rbp+0x6f]
   18082f751:	0f 28 d0             	movaps xmm2,xmm0
   18082f754:	c7 45 6f 00 00 00 00 	mov    DWORD PTR [rbp+0x6f],0x0
   18082f75b:	f3 0f 59 d6          	mulss  xmm2,xmm6
   18082f75f:	66 0f 6e 80 a4 00 00 	movd   xmm0,DWORD PTR [rax+0xa4]
   18082f766:	00 
   18082f767:	0f 5b c0             	cvtdq2ps xmm0,xmm0
   18082f76a:	f3 0f 59 d0          	mulss  xmm2,xmm0
   18082f76e:	f3 0f 5c ca          	subss  xmm1,xmm2
   18082f772:	f3 0f 11 4d 67       	movss  DWORD PTR [rbp+0x67],xmm1
   18082f777:	e8 e4 70 a1 ff       	call   0x180246860
   18082f77c:	48 8b 87 90 4b 00 00 	mov    rax,QWORD PTR [rdi+0x4b90]
   18082f783:	48 8b 4f 18          	mov    rcx,QWORD PTR [rdi+0x18]
   18082f787:	f3 0f 11 87 98 4a 00 	movss  DWORD PTR [rdi+0x4a98],xmm0
   18082f78e:	00 
   18082f78f:	48 8b 98 20 03 00 00 	mov    rbx,QWORD PTR [rax+0x320]
   18082f796:	e8 35 4d 52 01       	call   0x181d544d0
   18082f79b:	66 0f 6e c0          	movd   xmm0,eax
   18082f79f:	0f 5b c0             	cvtdq2ps xmm0,xmm0
   18082f7a2:	f3 0f 59 83 a8 0c 00 	mulss  xmm0,DWORD PTR [rbx+0xca8]
   18082f7a9:	00 
   18082f7aa:	0f 2f 87 98 4a 00 00 	comiss xmm0,DWORD PTR [rdi+0x4a98]
   18082f7b1:	0f 87 e1 00 00 00    	ja     0x18082f898
   18082f7b7:	48 8b 87 98 4b 00 00 	mov    rax,QWORD PTR [rdi+0x4b98]
   18082f7be:	80 b8 91 00 00 00 00 	cmp    BYTE PTR [rax+0x91],0x0
   18082f7c5:	0f 84 cd 00 00 00    	je     0x18082f898
   18082f7cb:	48 8b 47 18          	mov    rax,QWORD PTR [rdi+0x18]
   18082f7cf:	48 8d 4d 6f          	lea    rcx,[rbp+0x6f]
   18082f7d3:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
   18082f7d7:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   18082f7da:	e8 41 eb 1d 00       	call   0x180a0e320
   18082f7df:	4c 8d 87 9c 4a 00 00 	lea    r8,[rdi+0x4a9c]
   18082f7e6:	48 8d 55 67          	lea    rdx,[rbp+0x67]
   18082f7ea:	48 8d 4d 6f          	lea    rcx,[rbp+0x6f]
   18082f7ee:	e8 cd 41 a2 ff       	call   0x1802539c0
   18082f7f3:	80 38 ff             	cmp    BYTE PTR [rax],0xff
   18082f7f6:	0f 84 9c 00 00 00    	je     0x18082f898
   18082f7fc:	48 8b 87 98 4b 00 00 	mov    rax,QWORD PTR [rdi+0x4b98]
   18082f803:	48 8b cf             	mov    rcx,rdi

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082f806 <.text+0x82e806>:
   18082f806:	0f 29 bc 24 90 00 00 	movaps XMMWORD PTR [rsp+0x90],xmm7
   18082f80d:	00 
   18082f80e:	f3 0f 10 b8 94 00 00 	movss  xmm7,DWORD PTR [rax+0x94]
   18082f815:	00 
   18082f816:	e8 c5 e9 fa ff       	call   0x1807de1e0
   18082f81b:	84 c0                	test   al,al
   18082f81d:	74 0f                	je     0x18082f82e
   18082f81f:	48 8b 87 98 4b 00 00 	mov    rax,QWORD PTR [rdi+0x4b98]
   18082f826:	f3 0f 59 b8 98 00 00 	mulss  xmm7,DWORD PTR [rax+0x98]
   18082f82d:	00 
   18082f82e:	48 8b 87 98 4b 00 00 	mov    rax,QWORD PTR [rdi+0x4b98]
   18082f835:	48 8d 4d 67          	lea    rcx,[rbp+0x67]
   18082f839:	f3 0f 10 b0 9c 00 00 	movss  xmm6,DWORD PTR [rax+0x9c]
   18082f840:	00 
   18082f841:	48 8b 47 18          	mov    rax,QWORD PTR [rdi+0x18]
   18082f845:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
   18082f849:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   18082f84c:	e8 cf ea 1d 00       	call   0x180a0e320
   18082f851:	0f 28 d6             	movaps xmm2,xmm6
   18082f854:	48 8d 55 67          	lea    rdx,[rbp+0x67]
   18082f858:	48 8d 4d 6f          	lea    rcx,[rbp+0x6f]
   18082f85c:	e8 1f 28 a2 ff       	call   0x180252080
   18082f861:	0f 57 c0             	xorps  xmm0,xmm0
   18082f864:	f3 0f 10 08          	movss  xmm1,DWORD PTR [rax]
   18082f868:	f3 0f 11 8f 9c 4a 00 	movss  DWORD PTR [rdi+0x4a9c],xmm1
   18082f86f:	00 
   18082f870:	f3 0f 10 0d dc 7a 1a 	movss  xmm1,DWORD PTR [rip+0x21a7adc]        # 0x1829d7354
   18082f877:	02 
   18082f878:	ff 15 b2 39 17 02    	call   QWORD PTR [rip+0x21739b2]        # 0x1829a3230
   18082f87e:	0f 2f c7             	comiss xmm0,xmm7
   18082f881:	0f 28 bc 24 90 00 00 	movaps xmm7,XMMWORD PTR [rsp+0x90]
   18082f888:	00 
   18082f889:	76 0d                	jbe    0x18082f898

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082f88b <.text+0x82e88b>:
   18082f88b:	48 8b ce             	mov    rcx,rsi
   18082f88e:	e8 1d 6f fc ff       	call   0x1807f67b0
   18082f893:	e9 53 01 00 00       	jmp    0x18082f9eb
   18082f898:	48 8b ce             	mov    rcx,rsi
   18082f89b:	e8 50 12 00 00       	call   0x180830af0
   18082f8a0:	84 c0                	test   al,al
   18082f8a2:	0f 85 43 01 00 00    	jne    0x18082f9eb
   18082f8a8:	48 8b 9e 70 18 00 00 	mov    rbx,QWORD PTR [rsi+0x1870]
   18082f8af:	48 8d 55 c7          	lea    rdx,[rbp-0x39]
   18082f8b3:	45 33 f6             	xor    r14d,r14d
   18082f8b6:	4c 89 75 df          	mov    QWORD PTR [rbp-0x21],r14
   18082f8ba:	4c 89 75 e7          	mov    QWORD PTR [rbp-0x19],r14
   18082f8be:	48 8b 7b 18          	mov    rdi,QWORD PTR [rbx+0x18]
   18082f8c2:	44 89 75 d7          	mov    DWORD PTR [rbp-0x29],r14d
   18082f8c6:	48 8b cf             	mov    rcx,rdi
   18082f8c9:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   18082f8cc:	ff 90 c8 05 00 00    	call   QWORD PTR [rax+0x5c8]
   18082f8d2:	48 8b 43 18          	mov    rax,QWORD PTR [rbx+0x18]
   18082f8d6:	48 8d 55 c7          	lea    rdx,[rbp-0x39]
   18082f8da:	f3 0f 10 15 3a a8 32 	movss  xmm2,DWORD PTR [rip+0x232a83a]        # 0x182b5a11c
   18082f8e1:	02 
   18082f8e2:	4c 8b cf             	mov    r9,rdi
   18082f8e5:	c7 44 24 48 ff ff ff 	mov    DWORD PTR [rsp+0x48],0x7fffffff
   18082f8ec:	7f 
   18082f8ed:	4c 89 74 24 40       	mov    QWORD PTR [rsp+0x40],r14
   18082f8f2:	0f b6 88 48 03 00 00 	movzx  ecx,BYTE PTR [rax+0x348]
   18082f8f9:	48 8d 45 d7          	lea    rax,[rbp-0x29]
   18082f8fd:	44 89 74 24 38       	mov    DWORD PTR [rsp+0x38],r14d
   18082f902:	c7 44 24 30 04 00 00 	mov    DWORD PTR [rsp+0x30],0x4
   18082f909:	00 
   18082f90a:	c7 44 24 28 00 00 04 	mov    DWORD PTR [rsp+0x28],0x40000
   18082f911:	00 
   18082f912:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   18082f917:	e8 44 62 41 00       	call   0x180c45b60
   18082f91c:	44 39 75 d7          	cmp    DWORD PTR [rbp-0x29],r14d
   18082f920:	7e 70                	jle    0x18082f992
   18082f922:	48 8d 8e 30 18 00 00 	lea    rcx,[rsi+0x1830]
   18082f929:	41 b0 01             	mov    r8b,0x1
   18082f92c:	48 ba 00 00 00 00 01 	movabs rdx,0x100000000
   18082f933:	00 00 00 
   18082f936:	e8 55 33 8c 00       	call   0x1810f2c90
   18082f93b:	8b 45 eb             	mov    eax,DWORD PTR [rbp-0x15]
   18082f93e:	48 8b 55 df          	mov    rdx,QWORD PTR [rbp-0x21]
   18082f942:	44 89 75 d7          	mov    DWORD PTR [rbp-0x29],r14d
   18082f946:	a9 00 00 00 c0       	test   eax,0xc0000000
   18082f94b:	0f 85 9a 00 00 00    	jne    0x18082f9eb
   18082f951:	48 85 d2             	test   rdx,rdx
   18082f954:	74 1a                	je     0x18082f970
   18082f956:	48 8b 05 bb 3b 17 02 	mov    rax,QWORD PTR [rip+0x2173bbb]        # 0x1829a3518
   18082f95d:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   18082f960:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18082f963:	ff 50 18             	call   QWORD PTR [rax+0x18]
   18082f966:	8b 45 eb             	mov    eax,DWORD PTR [rbp-0x15]
   18082f969:	41 8b d6             	mov    edx,r14d
   18082f96c:	48 89 55 df          	mov    QWORD PTR [rbp-0x21],rdx
   18082f970:	44 89 75 e7          	mov    DWORD PTR [rbp-0x19],r14d
   18082f974:	a9 00 00 00 c0       	test   eax,0xc0000000
   18082f979:	75 70                	jne    0x18082f9eb
   18082f97b:	48 85 d2             	test   rdx,rdx
   18082f97e:	74 6b                	je     0x18082f9eb
   18082f980:	48 8b 05 91 3b 17 02 	mov    rax,QWORD PTR [rip+0x2173b91]        # 0x1829a3518
   18082f987:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   18082f98a:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18082f98d:	ff 50 18             	call   QWORD PTR [rax+0x18]
   18082f990:	eb 59                	jmp    0x18082f9eb
   18082f992:	8b 45 eb             	mov    eax,DWORD PTR [rbp-0x15]
   18082f995:	48 8b 55 df          	mov    rdx,QWORD PTR [rbp-0x21]
   18082f999:	44 89 75 d7          	mov    DWORD PTR [rbp-0x29],r14d
   18082f99d:	a9 00 00 00 c0       	test   eax,0xc0000000
   18082f9a2:	75 3f                	jne    0x18082f9e3
   18082f9a4:	48 85 d2             	test   rdx,rdx
   18082f9a7:	74 1a                	je     0x18082f9c3
   18082f9a9:	48 8b 05 68 3b 17 02 	mov    rax,QWORD PTR [rip+0x2173b68]        # 0x1829a3518
   18082f9b0:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   18082f9b3:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18082f9b6:	ff 50 18             	call   QWORD PTR [rax+0x18]
   18082f9b9:	8b 45 eb             	mov    eax,DWORD PTR [rbp-0x15]
   18082f9bc:	49 8b d6             	mov    rdx,r14
   18082f9bf:	48 89 55 df          	mov    QWORD PTR [rbp-0x21],rdx
   18082f9c3:	44 89 75 e7          	mov    DWORD PTR [rbp-0x19],r14d
   18082f9c7:	a9 00 00 00 c0       	test   eax,0xc0000000
   18082f9cc:	75 15                	jne    0x18082f9e3
   18082f9ce:	48 85 d2             	test   rdx,rdx
   18082f9d1:	74 10                	je     0x18082f9e3
   18082f9d3:	48 8b 05 3e 3b 17 02 	mov    rax,QWORD PTR [rip+0x2173b3e]        # 0x1829a3518
   18082f9da:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   18082f9dd:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18082f9e0:	ff 50 18             	call   QWORD PTR [rax+0x18]
   18082f9e3:	48 8b ce             	mov    rcx,rsi
   18082f9e6:	e8 d5 17 00 00       	call   0x1808311c0
   18082f9eb:	0f 28 b4 24 a0 00 00 	movaps xmm6,XMMWORD PTR [rsp+0xa0]
   18082f9f2:	00 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082f9f3 <.text+0x82e9f3>:
   18082f9f3:	48 8b 96 68 18 00 00 	mov    rdx,QWORD PTR [rsi+0x1868]
   18082f9fa:	48 8b 0d 07 0e af 03 	mov    rcx,QWORD PTR [rip+0x3af0e07]        # 0x184320808
   18082fa01:	e8 0a 5f 1c 00       	call   0x1809f5910
   18082fa06:	44 0f 28 84 24 80 00 	movaps xmm8,XMMWORD PTR [rsp+0x80]
   18082fa0d:	00 00 
   18082fa0f:	4c 8b b4 24 b8 00 00 	mov    r14,QWORD PTR [rsp+0xb8]
   18082fa16:	00 
   18082fa17:	48 8b bc 24 c8 00 00 	mov    rdi,QWORD PTR [rsp+0xc8]
   18082fa1e:	00 
   18082fa1f:	48 8b 9c 24 d0 00 00 	mov    rbx,QWORD PTR [rsp+0xd0]
   18082fa26:	00 
   18082fa27:	84 c0                	test   al,al
   18082fa29:	74 0c                	je     0x18082fa37

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082fa2b <.text+0x82ea2b>:
   18082fa2b:	48 8b 8e 70 18 00 00 	mov    rcx,QWORD PTR [rsi+0x1870]
   18082fa32:	e8 89 76 01 00       	call   0x1808470c0
   18082fa37:	48 81 c4 d8 00 00 00 	add    rsp,0xd8
   18082fa3e:	5e                   	pop    rsi
   18082fa3f:	5d                   	pop    rbp
   18082fa40:	c3                   	ret
