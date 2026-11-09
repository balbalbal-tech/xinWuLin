
verified-original-gs-derived.data:     file format binary


Disassembly of section .data:

0000000000710a0d <.data+0x310a0d>:
  710a0d:	83 45 98 01          	add    DWORD PTR [rbp-0x68],0x1
  710a11:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  710a14:	3b 85 44 f8 ff ff    	cmp    eax,DWORD PTR [rbp-0x7bc]
  710a1a:	0f 9c c0             	setl   al
  710a1d:	84 c0                	test   al,al
  710a1f:	0f 85 a8 ef ff ff    	jne    0x70f9cd
