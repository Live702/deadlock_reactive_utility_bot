
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001800946f0 <.text+0x936f0>:
   1800946f0:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
   1800946f5:	57                   	push   rdi
   1800946f6:	48 83 ec 30          	sub    rsp,0x30
   1800946fa:	65 48 8b 04 25 58 00 	mov    rax,QWORD PTR gs:0x58
   180094701:	00 00 
   180094703:	33 ff                	xor    edi,edi
   180094705:	8b 0d f5 74 51 04    	mov    ecx,DWORD PTR [rip+0x45174f5]        # 0x1845abc00
   18009470b:	ba 48 4b 00 00       	mov    edx,0x4b48
   180094710:	48 8b 1c c8          	mov    rbx,QWORD PTR [rax+rcx*8]
   180094714:	48 03 da             	add    rbx,rdx
   180094717:	8b 03                	mov    eax,DWORD PTR [rbx]
   180094719:	39 05 c1 c7 bc 03    	cmp    DWORD PTR [rip+0x3bcc7c1],eax        # 0x183c60ee0
   18009471f:	7f 3a                	jg     0x18009475b
   180094721:	44 0f b7 05 b3 c7 bc 	movzx  r8d,WORD PTR [rip+0x3bcc7b3]        # 0x183c60edc
   180094728:	03 
   180094729:	48 8d 05 b8 ed 66 03 	lea    rax,[rip+0x366edb8]        # 0x1837034e8
   180094730:	48 89 44 24 28       	mov    QWORD PTR [rsp+0x28],rax
   180094735:	48 8d 15 8c c6 aa 02 	lea    rdx,[rip+0x2aac68c]        # 0x182b40dc8
   18009473c:	45 33 c9             	xor    r9d,r9d
   18009473f:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180094744:	48 8d 0d 87 d9 bc 03 	lea    rcx,[rip+0x3bcd987]        # 0x183c620d2
   18009474b:	e8 10 cf 73 00       	call   0x1807d1660
   180094750:	48 8b 5c 24 40       	mov    rbx,QWORD PTR [rsp+0x40]
   180094755:	48 83 c4 30          	add    rsp,0x30
   180094759:	5f                   	pop    rdi
   18009475a:	c3                   	ret
   18009475b:	48 8d 0d 7e c7 bc 03 	lea    rcx,[rip+0x3bcc77e]        # 0x183c60ee0
   180094762:	e8 55 8b 83 02       	call   0x1828cd2bc
   180094767:	83 3d 72 c7 bc 03 ff 	cmp    DWORD PTR [rip+0x3bcc772],0xffffffff        # 0x183c60ee0
   18009476e:	75 b1                	jne    0x180094721
   180094770:	8b 03                	mov    eax,DWORD PTR [rbx]
   180094772:	39 05 e8 c5 bc 03    	cmp    DWORD PTR [rip+0x3bcc5e8],eax        # 0x183c60d60
   180094778:	7e 30                	jle    0x1800947aa
   18009477a:	48 8d 0d df c5 bc 03 	lea    rcx,[rip+0x3bcc5df]        # 0x183c60d60
   180094781:	e8 36 8b 83 02       	call   0x1828cd2bc
   180094786:	83 3d d3 c5 bc 03 ff 	cmp    DWORD PTR [rip+0x3bcc5d3],0xffffffff        # 0x183c60d60
   18009478d:	75 1b                	jne    0x1800947aa
   18009478f:	0f b7 d7             	movzx  edx,di
   180094792:	48 8d 0d c3 c5 bc 03 	lea    rcx,[rip+0x3bcc5c3]        # 0x183c60d5c
   180094799:	e8 c2 8b 57 00       	call   0x18060d360
   18009479e:	48 8d 0d bb c5 bc 03 	lea    rcx,[rip+0x3bcc5bb]        # 0x183c60d60
   1800947a5:	e8 a6 8a 83 02       	call   0x1828cd250
   1800947aa:	0f b7 15 ab c5 bc 03 	movzx  edx,WORD PTR [rip+0x3bcc5ab]        # 0x183c60d5c
   1800947b1:	48 8d 0d 24 c7 bc 03 	lea    rcx,[rip+0x3bcc724]        # 0x183c60edc
   1800947b8:	e8 a3 8b 57 00       	call   0x18060d360
   1800947bd:	48 8d 0d 1c c7 bc 03 	lea    rcx,[rip+0x3bcc71c]        # 0x183c60ee0
   1800947c4:	e8 87 8a 83 02       	call   0x1828cd250
   1800947c9:	e9 53 ff ff ff       	jmp    0x180094721
