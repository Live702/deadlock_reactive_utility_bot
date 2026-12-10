
2026.11.30-12.20_effort_bot-system-docs/2026.11.30-18.43_effort_reconstruction-review-n3/reference-6883.dll:     file format pei-x86-64


Disassembly of section .text:

000000018111f760 <.text+0x111e760>:
   18111f760:	mov    r11,rdx
   18111f763:	mov    r10,rcx
   18111f766:	mov    eax,0x1
   18111f76b:	nop    DWORD PTR [rax+rax*1+0x0]
   18111f770:	test   r11,rax
   18111f773:	je     0x18111f7cc
   18111f775:	mov    rcx,QWORD PTR [r10+0x8]
   18111f779:	test   r8b,0x1
   18111f77d:	mov    r9,rax
   18111f780:	mov    edx,0x0
   18111f785:	cmovne rdx,rax
   18111f789:	not    r9
   18111f78c:	and    rcx,r9
   18111f78f:	or     rdx,rcx
   18111f792:	mov    rcx,QWORD PTR [r10+0x10]
   18111f796:	mov    QWORD PTR [r10+0x8],rdx
   18111f79a:	test   r8b,0x2
   18111f79e:	mov    edx,0x0
   18111f7a3:	cmovne rdx,rax
   18111f7a7:	and    rcx,r9
   18111f7aa:	or     rdx,rcx
   18111f7ad:	mov    rcx,QWORD PTR [r10+0x18]
   18111f7b1:	mov    QWORD PTR [r10+0x10],rdx
   18111f7b5:	test   r8b,0x4
   18111f7b9:	mov    edx,0x0
   18111f7be:	cmovne rdx,rax
   18111f7c2:	and    rcx,r9
   18111f7c5:	or     rdx,rcx
   18111f7c8:	mov    QWORD PTR [r10+0x18],rdx
   18111f7cc:	add    rax,rax
   18111f7cf:	jne    0x18111f770
   18111f7d1:	ret
