
bot-6883/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180697b90 <.text+0x696b90>:
   180697b90:	83 b9 60 02 00 00 00 	cmp    DWORD PTR [rcx+0x260],0x0
   180697b97:	0f 85 0e 01 00 00    	jne    0x180697cab
   180697b9d:	0f b6 42 18          	movzx  eax,BYTE PTR [rdx+0x18]
   180697ba1:	83 f8 05             	cmp    eax,0x5
   180697ba4:	0f 87 01 01 00 00    	ja     0x180697cab
   180697baa:	4c 8d 0d 4f 84 96 ff 	lea    r9,[rip+0xffffffffff96844f]        # 0x180000000
   180697bb1:	45 8b 84 81 ac 7c 69 	mov    r8d,DWORD PTR [r9+rax*4+0x697cac]
   180697bb8:	00 
   180697bb9:	4d 03 c1             	add    r8,r9
   180697bbc:	41 ff e0             	jmp    r8
   180697bbf:	0f 10 02             	movups xmm0,XMMWORD PTR [rdx]
   180697bc2:	0f 11 81 a0 01 00 00 	movups XMMWORD PTR [rcx+0x1a0],xmm0
   180697bc9:	f2 0f 10 4a 10       	movsd  xmm1,QWORD PTR [rdx+0x10]
   180697bce:	f2 0f 11 89 b0 01 00 	movsd  QWORD PTR [rcx+0x1b0],xmm1
   180697bd5:	00 
   180697bd6:	0f b6 42 18          	movzx  eax,BYTE PTR [rdx+0x18]
   180697bda:	88 81 b8 01 00 00    	mov    BYTE PTR [rcx+0x1b8],al
   180697be0:	f2 0f 10 42 1c       	movsd  xmm0,QWORD PTR [rdx+0x1c]
   180697be5:	f2 0f 11 81 bc 01 00 	movsd  QWORD PTR [rcx+0x1bc],xmm0
   180697bec:	00 
   180697bed:	8b 42 24             	mov    eax,DWORD PTR [rdx+0x24]
   180697bf0:	89 81 c4 01 00 00    	mov    DWORD PTR [rcx+0x1c4],eax
   180697bf6:	f2 0f 10 42 28       	movsd  xmm0,QWORD PTR [rdx+0x28]
   180697bfb:	f2 0f 11 81 c8 01 00 	movsd  QWORD PTR [rcx+0x1c8],xmm0
   180697c02:	00 
   180697c03:	8b 42 30             	mov    eax,DWORD PTR [rdx+0x30]
   180697c06:	89 81 d0 01 00 00    	mov    DWORD PTR [rcx+0x1d0],eax
   180697c0c:	8b 42 34             	mov    eax,DWORD PTR [rdx+0x34]
   180697c0f:	89                   	.byte 0x89
