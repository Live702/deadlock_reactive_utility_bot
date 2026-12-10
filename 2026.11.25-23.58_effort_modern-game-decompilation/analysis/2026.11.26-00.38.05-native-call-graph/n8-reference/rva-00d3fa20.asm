
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d3fa20 <.text+0xd3ea20>:
   180d3fa20:	4c 8b dc             	mov    r11,rsp
   180d3fa23:	45 88 43 18          	mov    BYTE PTR [r11+0x18],r8b
   180d3fa27:	55                   	push   rbp
   180d3fa28:	53                   	push   rbx
   180d3fa29:	41 54                	push   r12
   180d3fa2b:	48 8b ec             	mov    rbp,rsp
   180d3fa2e:	48 81 ec 80 00 00 00 	sub    rsp,0x80
   180d3fa35:	4c 8b a1 50 0c 00 00 	mov    r12,QWORD PTR [rcx+0xc50]
   180d3fa3c:	48 8b d9             	mov    rbx,rcx
   180d3fa3f:	49 81 c4 00 01 00 00 	add    r12,0x100

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d3fa46 <.text+0xd3ea46>:
   180d3fa46:	4d 89 6b d8          	mov    QWORD PTR [r11-0x28],r13
   180d3fa4a:	4d 89 7b c8          	mov    QWORD PTR [r11-0x38],r15
   180d3fa4e:	4c 89 65 20          	mov    QWORD PTR [rbp+0x20],r12
   180d3fa52:	4d 8b 7c 24 08       	mov    r15,QWORD PTR [r12+0x8]
   180d3fa57:	49 63 04 24          	movsxd rax,DWORD PTR [r12]
   180d3fa5b:	4d 8d 2c 87          	lea    r13,[r15+rax*4]
   180d3fa5f:	4d 3b fd             	cmp    r15,r13
   180d3fa62:	0f 84 02 02 00 00    	je     0x180d3fc6a

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d3fa68 <.text+0xd3ea68>:
   180d3fa68:	49 89 73 10          	mov    QWORD PTR [r11+0x10],rsi
   180d3fa6c:	4c 8d 25 35 53 ee 01 	lea    r12,[rip+0x1ee5335]        # 0x182c24da8
   180d3fa73:	49 89 7b e0          	mov    QWORD PTR [r11-0x20],rdi
   180d3fa77:	33 ff                	xor    edi,edi
   180d3fa79:	4d 89 73 d0          	mov    QWORD PTR [r11-0x30],r14
   180d3fa7d:	4c 8d 35 bc 51 ee 01 	lea    r14,[rip+0x1ee51bc]        # 0x182c24c40
   180d3fa84:	41 8b 07             	mov    eax,DWORD PTR [r15]
   180d3fa87:	83 f8 ff             	cmp    eax,0xffffffff
   180d3fa8a:	0f 84 32 01 00 00    	je     0x180d3fbc2
   180d3fa90:	4c 8b 05 b9 c4 c8 02 	mov    r8,QWORD PTR [rip+0x2c8c4b9]        # 0x1839cbf50
   180d3fa97:	4d 85 c0             	test   r8,r8
   180d3fa9a:	0f 84 22 01 00 00    	je     0x180d3fbc2
   180d3faa0:	83 f8 fe             	cmp    eax,0xfffffffe
   180d3faa3:	74 2f                	je     0x180d3fad4
   180d3faa5:	8b c8                	mov    ecx,eax
   180d3faa7:	81 e1 ff 7f 00 00    	and    ecx,0x7fff
   180d3faad:	8b d1                	mov    edx,ecx
   180d3faaf:	48 c1 e9 09          	shr    rcx,0x9
   180d3fab3:	4d 8b 0c c8          	mov    r9,QWORD PTR [r8+rcx*8]
   180d3fab7:	4d 85 c9             	test   r9,r9
   180d3faba:	74 18                	je     0x180d3fad4
   180d3fabc:	81 e2 ff 01 00 00    	and    edx,0x1ff
   180d3fac2:	48 6b ca 70          	imul   rcx,rdx,0x70
   180d3fac6:	49 03 c9             	add    rcx,r9
   180d3fac9:	74 09                	je     0x180d3fad4
   180d3facb:	39 41 10             	cmp    DWORD PTR [rcx+0x10],eax
   180d3face:	48 0f 45 cf          	cmovne rcx,rdi
   180d3fad2:	eb 03                	jmp    0x180d3fad7
   180d3fad4:	48 8b cf             	mov    rcx,rdi
   180d3fad7:	48 85 c9             	test   rcx,rcx
   180d3fada:	0f 84 e2 00 00 00    	je     0x180d3fbc2
   180d3fae0:	48 8b 39             	mov    rdi,QWORD PTR [rcx]
   180d3fae3:	48 8b f7             	mov    rsi,rdi
   180d3fae6:	48 85 ff             	test   rdi,rdi
   180d3fae9:	74 67                	je     0x180d3fb52
   180d3faeb:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   180d3faee:	48 8b cf             	mov    rcx,rdi
   180d3faf1:	ff 90 38 05 00 00    	call   QWORD PTR [rax+0x538]
   180d3faf7:	84 c0                	test   al,al
   180d3faf9:	74 57                	je     0x180d3fb52
   180d3fafb:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   180d3fafe:	48 8b cf             	mov    rcx,rdi
   180d3fb01:	ff 90 d8 0c 00 00    	call   QWORD PTR [rax+0xcd8]
   180d3fb07:	84 c0                	test   al,al
   180d3fb09:	75 40                	jne    0x180d3fb4b
   180d3fb0b:	41 b0 01             	mov    r8b,0x1
   180d3fb0e:	48 8b d3             	mov    rdx,rbx
   180d3fb11:	48 8b cf             	mov    rcx,rdi
   180d3fb14:	e8 67 45 b0 ff       	call   0x180844080
   180d3fb19:	84 c0                	test   al,al
   180d3fb1b:	74 2e                	je     0x180d3fb4b
   180d3fb1d:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   180d3fb20:	48 8b cb             	mov    rcx,rbx
   180d3fb23:	ff 90 08 02 00 00    	call   QWORD PTR [rax+0x208]
   180d3fb29:	83 f8 04             	cmp    eax,0x4
   180d3fb2c:	74 1d                	je     0x180d3fb4b
   180d3fb2e:	48 8d 0d cb 0a 04 03 	lea    rcx,[rip+0x3040acb]        # 0x183d80600
   180d3fb35:	e8 d6 bd 52 ff       	call   0x18026b910
   180d3fb3a:	0f 28 c8             	movaps xmm1,xmm0
   180d3fb3d:	41 b8 02 00 00 00    	mov    r8d,0x2
   180d3fb43:	48 8b cf             	mov    rcx,rdi
   180d3fb46:	e8 85 bf ab ff       	call   0x1807fbad0
   180d3fb4b:	4c 8d 35 ee 50 ee 01 	lea    r14,[rip+0x1ee50ee]        # 0x182c24c40
   180d3fb52:	33 ff                	xor    edi,edi
   180d3fb54:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   180d3fb57:	48 8b d6             	mov    rdx,rsi
   180d3fb5a:	48 8b cb             	mov    rcx,rbx
   180d3fb5d:	ff 90 10 02 00 00    	call   QWORD PTR [rax+0x210]
   180d3fb63:	83 e8 01             	sub    eax,0x1
   180d3fb66:	74 6f                	je     0x180d3fbd7
   180d3fb68:	83 e8 01             	sub    eax,0x1
   180d3fb6b:	74 5a                	je     0x180d3fbc7
   180d3fb6d:	83 e8 01             	sub    eax,0x1
   180d3fb70:	0f 84 d1 00 00 00    	je     0x180d3fc47
   180d3fb76:	83 f8 01             	cmp    eax,0x1
   180d3fb79:	0f 84 c8 00 00 00    	je     0x180d3fc47
   180d3fb7f:	48 8b 46 10          	mov    rax,QWORD PTR [rsi+0x10]
   180d3fb83:	4c 8d 0d 1c 14 c8 01 	lea    r9,[rip+0x1c8141c]        # 0x1829c0fa6
   180d3fb8a:	4c 8d 05 15 14 c8 01 	lea    r8,[rip+0x1c81415]        # 0x1829c0fa6
   180d3fb91:	48 8d 15 20 52 ee 01 	lea    rdx,[rip+0x1ee5220]        # 0x182c24db8
   180d3fb98:	48 8b 48 20          	mov    rcx,QWORD PTR [rax+0x20]
   180d3fb9c:	48 8b 43 10          	mov    rax,QWORD PTR [rbx+0x10]
   180d3fba0:	48 85 c9             	test   rcx,rcx
   180d3fba3:	4c 0f 45 c9          	cmovne r9,rcx
   180d3fba7:	48 8b 48 20          	mov    rcx,QWORD PTR [rax+0x20]
   180d3fbab:	48 85 c9             	test   rcx,rcx
   180d3fbae:	4c 0f 45 c1          	cmovne r8,rcx
   180d3fbb2:	b9 02 00 00 00       	mov    ecx,0x2
   180d3fbb7:	ff 15 13 34 c6 01    	call   QWORD PTR [rip+0x1c63413]        # 0x1829a2fd0
   180d3fbbd:	e9 85 00 00 00       	jmp    0x180d3fc47
   180d3fbc2:	48 8b f7             	mov    rsi,rdi
   180d3fbc5:	eb 8d                	jmp    0x180d3fb54
   180d3fbc7:	8b 15 97 b0 e8 02    	mov    edx,DWORD PTR [rip+0x2e8b097]        # 0x183bcac64
   180d3fbcd:	48 c7 45 a8 62 04 00 	mov    QWORD PTR [rbp-0x58],0x462
   180d3fbd4:	00 
   180d3fbd5:	eb 46                	jmp    0x180d3fc1d
   180d3fbd7:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   180d3fbda:	48 8b d6             	mov    rdx,rsi
   180d3fbdd:	48 8b cb             	mov    rcx,rbx
   180d3fbe0:	ff 90 18 02 00 00    	call   QWORD PTR [rax+0x218]
   180d3fbe6:	85 c0                	test   eax,eax
   180d3fbe8:	79 10                	jns    0x180d3fbfa
   180d3fbea:	8b 15 78 b0 e8 02    	mov    edx,DWORD PTR [rip+0x2e8b078]        # 0x183bcac68
   180d3fbf0:	48 c7 45 a8 54 04 00 	mov    QWORD PTR [rbp-0x58],0x454
   180d3fbf7:	00 
   180d3fbf8:	eb 23                	jmp    0x180d3fc1d
   180d3fbfa:	83 f8 0a             	cmp    eax,0xa
   180d3fbfd:	7e 10                	jle    0x180d3fc0f
   180d3fbff:	8b 15 6b b0 e8 02    	mov    edx,DWORD PTR [rip+0x2e8b06b]        # 0x183bcac70
   180d3fc05:	48 c7 45 a8 58 04 00 	mov    QWORD PTR [rbp-0x58],0x458
   180d3fc0c:	00 
   180d3fc0d:	eb 0e                	jmp    0x180d3fc1d
   180d3fc0f:	8b 15 4b b0 e8 02    	mov    edx,DWORD PTR [rip+0x2e8b04b]        # 0x183bcac60
   180d3fc15:	48 c7 45 a8 5c 04 00 	mov    QWORD PTR [rbp-0x58],0x45c
   180d3fc1c:	00 
   180d3fc1d:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   180d3fc20:	4c 8d 45 c0          	lea    r8,[rbp-0x40]
   180d3fc24:	4c 89 75 a0          	mov    QWORD PTR [rbp-0x60],r14
   180d3fc28:	48 8b cb             	mov    rcx,rbx
   180d3fc2b:	0f 10 45 a0          	movups xmm0,XMMWORD PTR [rbp-0x60]
   180d3fc2f:	4c 89 65 b0          	mov    QWORD PTR [rbp-0x50],r12
   180d3fc33:	f2 0f 10 4d b0       	movsd  xmm1,QWORD PTR [rbp-0x50]
   180d3fc38:	0f 29 45 c0          	movaps XMMWORD PTR [rbp-0x40],xmm0
   180d3fc3c:	f2 0f 11 4d d0       	movsd  QWORD PTR [rbp-0x30],xmm1
   180d3fc41:	ff 90 50 0d 00 00    	call   QWORD PTR [rax+0xd50]
   180d3fc47:	49 83 c7 04          	add    r15,0x4
   180d3fc4b:	4d 3b fd             	cmp    r15,r13
   180d3fc4e:	0f 85 30 fe ff ff    	jne    0x180d3fa84
   180d3fc54:	4c 8b 74 24 68       	mov    r14,QWORD PTR [rsp+0x68]
   180d3fc59:	48 8b 7c 24 78       	mov    rdi,QWORD PTR [rsp+0x78]
   180d3fc5e:	48 8b b4 24 a8 00 00 	mov    rsi,QWORD PTR [rsp+0xa8]
   180d3fc65:	00 
   180d3fc66:	4c 8b 65 20          	mov    r12,QWORD PTR [rbp+0x20]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d3fc6a <.text+0xd3ec6a>:
   180d3fc6a:	80 7d 30 00          	cmp    BYTE PTR [rbp+0x30],0x0
   180d3fc6e:	4c 8b 7c 24 60       	mov    r15,QWORD PTR [rsp+0x60]
   180d3fc73:	4c 8b 6c 24 70       	mov    r13,QWORD PTR [rsp+0x70]
   180d3fc78:	74 19                	je     0x180d3fc93

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d3fc7a <.text+0xd3ec7a>:
   180d3fc7a:	48 8b 8b 40 0d 00 00 	mov    rcx,QWORD PTR [rbx+0xd40]
   180d3fc81:	4d 8b 44 24 08       	mov    r8,QWORD PTR [r12+0x8]
   180d3fc86:	41 8b 14 24          	mov    edx,DWORD PTR [r12]
   180d3fc8a:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180d3fc8d:	ff 90 c8 00 00 00    	call   QWORD PTR [rax+0xc8]
   180d3fc93:	48 81 c4 80 00 00 00 	add    rsp,0x80
   180d3fc9a:	41 5c                	pop    r12
   180d3fc9c:	5b                   	pop    rbx
   180d3fc9d:	5d                   	pop    rbp
   180d3fc9e:	c3                   	ret
