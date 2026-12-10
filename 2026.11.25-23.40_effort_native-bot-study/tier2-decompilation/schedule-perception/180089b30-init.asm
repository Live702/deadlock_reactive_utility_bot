
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180089b30 <.text+0x88b30>:
   180089b30:	40 55                	rex push rbp
   180089b32:	41 56                	push   r14
   180089b34:	48 83 ec 58          	sub    rsp,0x58
   180089b38:	8b 0d c2 20 52 04    	mov    ecx,DWORD PTR [rip+0x45220c2]        # 0x1845abc00
   180089b3e:	45 33 f6             	xor    r14d,r14d
   180089b41:	65 48 8b 04 25 58 00 	mov    rax,QWORD PTR gs:0x58
   180089b48:	00 00 
   180089b4a:	ba 48 4b 00 00       	mov    edx,0x4b48
   180089b4f:	48 8b 04 c8          	mov    rax,QWORD PTR [rax+rcx*8]
   180089b53:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
   180089b56:	39 05 f8 0f bb 03    	cmp    DWORD PTR [rip+0x3bb0ff8],eax        # 0x183c3ab54
   180089b5c:	0f 8f d4 01 00 00    	jg     0x180089d36
   180089b62:	48 8d 0d a7 3a a9 02 	lea    rcx,[rip+0x2a93aa7]        # 0x182b1d610
   180089b69:	ff 15 71 97 91 02    	call   QWORD PTR [rip+0x2919771]        # 0x1829a32e0
   180089b6f:	41 b1 01             	mov    r9b,0x1
   180089b72:	c7 44 24 48 01 00 00 	mov    DWORD PTR [rsp+0x48],0x1
   180089b79:	00 
   180089b7a:	4c 8d 44 24 40       	lea    r8,[rsp+0x40]
   180089b7f:	48 89 05 ea 8f ba 03 	mov    QWORD PTR [rip+0x3ba8fea],rax        # 0x183c32b70
   180089b86:	48 8d 54 24 20       	lea    rdx,[rsp+0x20]
   180089b8b:	48 89 44 24 40       	mov    QWORD PTR [rsp+0x40],rax
   180089b90:	48 8d 0d 61 0a 67 03 	lea    rcx,[rip+0x3670a61]        # 0x1836fa5f8
   180089b97:	e8 14 1f 66 00       	call   0x1806ebab0
   180089b9c:	83 7c 24 24 ff       	cmp    DWORD PTR [rsp+0x24],0xffffffff
   180089ba1:	74 06                	je     0x180089ba9
   180089ba3:	ff 15 7f 97 91 02    	call   QWORD PTR [rip+0x291977f]        # 0x1829a3328
   180089ba9:	48 8b 44 24 20       	mov    rax,QWORD PTR [rsp+0x20]
   180089bae:	f2 0f 10 44 24 20    	movsd  xmm0,QWORD PTR [rsp+0x20]
   180089bb4:	8b 6c 24 28          	mov    ebp,DWORD PTR [rsp+0x28]
   180089bb8:	48 c1 e8 20          	shr    rax,0x20
   180089bbc:	f2 0f 11 44 24 70    	movsd  QWORD PTR [rsp+0x70],xmm0
   180089bc2:	83 f8 ff             	cmp    eax,0xffffffff
   180089bc5:	74 3a                	je     0x180089c01
   180089bc7:	f7 05 33 0a 67 03 ff 	test   DWORD PTR [rip+0x3670a33],0x7fffffff        # 0x1836fa604
   180089bce:	ff ff 7f 
   180089bd1:	48 8b 0d 30 0a 67 03 	mov    rcx,QWORD PTR [rip+0x3670a30]        # 0x1836fa608
   180089bd8:	48 98                	cdqe
   180089bda:	49 0f 44 ce          	cmove  rcx,r14
   180089bde:	48 c1 e0 05          	shl    rax,0x5
   180089be2:	48 03 c8             	add    rcx,rax
   180089be5:	4c 89 71 10          	mov    QWORD PTR [rcx+0x10],r14
   180089be9:	48 8b 44 24 40       	mov    rax,QWORD PTR [rsp+0x40]
   180089bee:	48 89 41 10          	mov    QWORD PTR [rcx+0x10],rax
   180089bf2:	8b 44 24 48          	mov    eax,DWORD PTR [rsp+0x48]
   180089bf6:	89 41 18             	mov    DWORD PTR [rcx+0x18],eax
   180089bf9:	48 83 c4 58          	add    rsp,0x58
   180089bfd:	41 5e                	pop    r14
   180089bff:	5d                   	pop    rbp
   180089c00:	c3                   	ret

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180089c01 <.text+0x88c01>:
   180089c01:	48 89 b4 24 80 00 00 	mov    QWORD PTR [rsp+0x80],rsi
   180089c08:	00 
   180089c09:	48 63 35 08 0a 67 03 	movsxd rsi,DWORD PTR [rip+0x3670a08]        # 0x1836fa618
   180089c10:	83 fe ff             	cmp    esi,0xffffffff
   180089c13:	0f 85 93 00 00 00    	jne    0x180089cac
   180089c19:	48 63 35 e0 09 67 03 	movsxd rsi,DWORD PTR [rip+0x36709e0]        # 0x1836fa600
   180089c20:	48 8d 0d d9 09 67 03 	lea    rcx,[rip+0x36709d9]        # 0x1836fa600

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180089c27 <.text+0x88c27>:
   180089c27:	48 89 5c 24 78       	mov    QWORD PTR [rsp+0x78],rbx
   180089c2c:	45 33 c0             	xor    r8d,r8d
   180089c2f:	48 89 7c 24 50       	mov    QWORD PTR [rsp+0x50],rdi
   180089c34:	8d 5e 01             	lea    ebx,[rsi+0x1]
   180089c37:	8b d3                	mov    edx,ebx
   180089c39:	e8 12 0d 66 00       	call   0x1806ea950
   180089c3e:	44 8b 05 bf 09 67 03 	mov    r8d,DWORD PTR [rip+0x36709bf]        # 0x1836fa604
   180089c45:	41 f7 c0 ff ff ff 7f 	test   r8d,0x7fffffff
   180089c4c:	48 8b 15 b5 09 67 03 	mov    rdx,QWORD PTR [rip+0x36709b5]        # 0x1836fa608
   180089c53:	48 63 fb             	movsxd rdi,ebx
   180089c56:	48 8b ca             	mov    rcx,rdx
   180089c59:	49 0f 44 ce          	cmove  rcx,r14
   180089c5d:	48 8b de             	mov    rbx,rsi
   180089c60:	48 c1 e7 05          	shl    rdi,0x5
   180089c64:	48 c1 e3 05          	shl    rbx,0x5
   180089c68:	48 03 f9             	add    rdi,rcx
   180089c6b:	48 03 d9             	add    rbx,rcx
   180089c6e:	48 3b df             	cmp    rbx,rdi
   180089c71:	73 21                	jae    0x180089c94
   180089c73:	f6 c3 07             	test   bl,0x7
   180089c76:	74 05                	je     0x180089c7d
   180089c78:	e8 93 3e 82 02       	call   0x1828adb10
   180089c7d:	48 83 c3 20          	add    rbx,0x20
   180089c81:	48 3b df             	cmp    rbx,rdi
   180089c84:	72 ed                	jb     0x180089c73
   180089c86:	48 8b 15 7b 09 67 03 	mov    rdx,QWORD PTR [rip+0x367097b]        # 0x1836fa608
   180089c8d:	44 8b 05 70 09 67 03 	mov    r8d,DWORD PTR [rip+0x3670970]        # 0x1836fa604
   180089c94:	ff 05 66 09 67 03    	inc    DWORD PTR [rip+0x3670966]        # 0x1836fa600
   180089c9a:	f2 0f 10 44 24 70    	movsd  xmm0,QWORD PTR [rsp+0x70]
   180089ca0:	48 8b 7c 24 50       	mov    rdi,QWORD PTR [rsp+0x50]
   180089ca5:	48 8b 5c 24 78       	mov    rbx,QWORD PTR [rsp+0x78]
   180089caa:	eb 2d                	jmp    0x180089cd9

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180089cac <.text+0x88cac>:
   180089cac:	44 8b 05 51 09 67 03 	mov    r8d,DWORD PTR [rip+0x3670951]        # 0x1836fa604
   180089cb3:	48 8b c6             	mov    rax,rsi
   180089cb6:	48 8b 15 4b 09 67 03 	mov    rdx,QWORD PTR [rip+0x367094b]        # 0x1836fa608
   180089cbd:	41 f7 c0 ff ff ff 7f 	test   r8d,0x7fffffff
   180089cc4:	48 8b ca             	mov    rcx,rdx
   180089cc7:	49 0f 44 ce          	cmove  rcx,r14
   180089ccb:	48 c1 e0 05          	shl    rax,0x5
   180089ccf:	8b 44 08 04          	mov    eax,DWORD PTR [rax+rcx*1+0x4]
   180089cd3:	89 05 3f 09 67 03    	mov    DWORD PTR [rip+0x367093f],eax        # 0x1836fa618
   180089cd9:	41 f7 c0 ff ff ff 7f 	test   r8d,0x7fffffff
   180089ce0:	f2 0f 11 44 24 30    	movsd  QWORD PTR [rsp+0x30],xmm0
   180089ce6:	4c 63 c6             	movsxd r8,esi
   180089ce9:	48 8d 0d 10 09 67 03 	lea    rcx,[rip+0x3670910]        # 0x1836fa600
   180089cf0:	49 0f 44 d6          	cmove  rdx,r14
   180089cf4:	89 6c 24 38          	mov    DWORD PTR [rsp+0x38],ebp
   180089cf8:	49 c1 e0 05          	shl    r8,0x5
   180089cfc:	4d 89 74 10 10       	mov    QWORD PTR [r8+rdx*1+0x10],r14
   180089d01:	48 8b 44 24 40       	mov    rax,QWORD PTR [rsp+0x40]
   180089d06:	49 89 44 10 10       	mov    QWORD PTR [r8+rdx*1+0x10],rax
   180089d0b:	8b 44 24 48          	mov    eax,DWORD PTR [rsp+0x48]
   180089d0f:	41 89 44 10 18       	mov    DWORD PTR [r8+rdx*1+0x18],eax
   180089d14:	4c 8d 44 24 30       	lea    r8,[rsp+0x30]
   180089d19:	8b d6                	mov    edx,esi
   180089d1b:	e8 e0 92 66 00       	call   0x1806f3000
   180089d20:	ff 05 ee 08 67 03    	inc    DWORD PTR [rip+0x36708ee]        # 0x1836fa614
   180089d26:	48 8b b4 24 80 00 00 	mov    rsi,QWORD PTR [rsp+0x80]
   180089d2d:	00 
   180089d2e:	48 83 c4 58          	add    rsp,0x58
   180089d32:	41 5e                	pop    r14
   180089d34:	5d                   	pop    rbp
   180089d35:	c3                   	ret

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180089d36 <.text+0x88d36>:
   180089d36:	48 8d 0d 17 0e bb 03 	lea    rcx,[rip+0x3bb0e17]        # 0x183c3ab54
   180089d3d:	e8 7a 35 84 02       	call   0x1828cd2bc
   180089d42:	83 3d 0b 0e bb 03 ff 	cmp    DWORD PTR [rip+0x3bb0e0b],0xffffffff        # 0x183c3ab54
   180089d49:	0f 85 13 fe ff ff    	jne    0x180089b62
   180089d4f:	48 8d 0d aa 86 8a 02 	lea    rcx,[rip+0x28a86aa]        # 0x182932400
   180089d56:	44 88 35 9b 08 67 03 	mov    BYTE PTR [rip+0x367089b],r14b        # 0x1836fa5f8
   180089d5d:	4c 89 35 9c 08 67 03 	mov    QWORD PTR [rip+0x367089c],r14        # 0x1836fa600
   180089d64:	4c 89 35 9d 08 67 03 	mov    QWORD PTR [rip+0x367089d],r14        # 0x1836fa608
   180089d6b:	c7 05 9b 08 67 03 ff 	mov    DWORD PTR [rip+0x367089b],0xffffffff        # 0x1836fa610
   180089d72:	ff ff ff 
   180089d75:	44 89 35 98 08 67 03 	mov    DWORD PTR [rip+0x3670898],r14d        # 0x1836fa614
   180089d7c:	c7 05 92 08 67 03 ff 	mov    DWORD PTR [rip+0x3670892],0xffffffff        # 0x1836fa618
   180089d83:	ff ff ff 
   180089d86:	e8 2d 39 84 02       	call   0x1828cd6b8
   180089d8b:	48 8d 0d c2 0d bb 03 	lea    rcx,[rip+0x3bb0dc2]        # 0x183c3ab54
   180089d92:	e8 b9 34 84 02       	call   0x1828cd250
   180089d97:	e9 c6 fd ff ff       	jmp    0x180089b62
