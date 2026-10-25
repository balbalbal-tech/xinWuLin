
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005adbb0:
  5adbb0:	8b 90 e4 00 00 00    	mov    edx,DWORD PTR [rax+0xe4]
  5adbb6:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5adbba:	89 90 20 12 00 00    	mov    DWORD PTR [rax+0x1220],edx
  5adbc0:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adbc4:	0f b6 80 94 00 00 00 	movzx  eax,BYTE PTR [rax+0x94]
  5adbcb:	84 c0                	test   al,al
  5adbcd:	74 1d                	je     5adbec
  5adbcf:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adbd3:	48 05 94 00 00 00    	add    rax,0x94
  5adbd9:	48 89 c7             	mov    rdi,rax
  5adbdc:	e8 95 90 04 00       	call   5f6c76
  5adbe1:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5adbe5:	48 89 82 18 12 00 00 	mov    QWORD PTR [rdx+0x1218],rax
