
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000f5713a:
  f5713a:	55                   	push   rbp
  f5713b:	48 89 e5             	mov    rbp,rsp
  f5713e:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f57142:	89 f0                	mov    eax,esi
  f57144:	88 45 f4             	mov    BYTE PTR [rbp-0xc],al
  f57147:	80 7d f4 40          	cmp    BYTE PTR [rbp-0xc],0x40
  f5714b:	7e 06                	jle    f57153
  f5714d:	80 7d f4 5a          	cmp    BYTE PTR [rbp-0xc],0x5a
  f57151:	7e 30                	jle    f57183
  f57153:	80 7d f4 60          	cmp    BYTE PTR [rbp-0xc],0x60
  f57157:	7e 06                	jle    f5715f
  f57159:	80 7d f4 7a          	cmp    BYTE PTR [rbp-0xc],0x7a
  f5715d:	7e 24                	jle    f57183
  f5715f:	80 7d f4 2f          	cmp    BYTE PTR [rbp-0xc],0x2f
  f57163:	7e 06                	jle    f5716b
  f57165:	80 7d f4 39          	cmp    BYTE PTR [rbp-0xc],0x39
  f57169:	7e 18                	jle    f57183
  f5716b:	80 7d f4 24          	cmp    BYTE PTR [rbp-0xc],0x24
  f5716f:	74 12                	je     f57183
  f57171:	80 7d f4 2e          	cmp    BYTE PTR [rbp-0xc],0x2e
  f57175:	74 0c                	je     f57183
  f57177:	80 7d f4 5f          	cmp    BYTE PTR [rbp-0xc],0x5f
  f5717b:	74 06                	je     f57183
  f5717d:	80 7d f4 2d          	cmp    BYTE PTR [rbp-0xc],0x2d
  f57181:	75 07                	jne    f5718a
  f57183:	b8 01 00 00 00       	mov    eax,0x1
  f57188:	eb 05                	jmp    f5718f
  f5718a:	b8 00 00 00 00       	mov    eax,0x0
  f5718f:	c9                   	leave
  f57190:	c3                   	ret
