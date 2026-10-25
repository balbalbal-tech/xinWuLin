
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005adbec:
  5adbec:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  5adbf3:	e9 4a 01 00 00       	jmp    5add42
  5adbf8:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5adbfb:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adbff:	48 63 d2             	movsxd rdx,edx
  5adc02:	48 83 c2 40          	add    rdx,0x40
  5adc06:	0f b7 04 50          	movzx  eax,WORD PTR [rax+rdx*2]
  5adc0a:	66 85 c0             	test   ax,ax
  5adc0d:	74 18                	je     5adc27
  5adc0f:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5adc12:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adc16:	48 63 d2             	movsxd rdx,edx
  5adc19:	48 83 c2 40          	add    rdx,0x40
  5adc1d:	0f b7 44 50 08       	movzx  eax,WORD PTR [rax+rdx*2+0x8]
  5adc22:	66 85 c0             	test   ax,ax
  5adc25:	75 50                	jne    5adc77
  5adc27:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5adc2a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5adc2e:	48 63 d2             	movsxd rdx,edx
  5adc31:	48 81 c2 c8 03 00 00 	add    rdx,0x3c8
  5adc38:	c7 44 90 0c 00 00 00 	mov    DWORD PTR [rax+rdx*4+0xc],0x0
  5adc3f:	00 
  5adc40:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5adc43:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5adc47:	48 63 d2             	movsxd rdx,edx
  5adc4a:	48 81 c2 cc 03 00 00 	add    rdx,0x3cc
  5adc51:	c7 44 90 0c 00 00 00 	mov    DWORD PTR [rax+rdx*4+0xc],0x0
  5adc58:	00 
  5adc59:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5adc5c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5adc60:	48 63 d2             	movsxd rdx,edx
  5adc63:	48 81 c2 d0 03 00 00 	add    rdx,0x3d0
  5adc6a:	c7 44 90 0c 00 00 00 	mov    DWORD PTR [rax+rdx*4+0xc],0x0
  5adc71:	00 
  5adc72:	e9 c7 00 00 00       	jmp    5add3e
  5adc77:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5adc7a:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adc7e:	48 63 d2             	movsxd rdx,edx
  5adc81:	48 83 c2 40          	add    rdx,0x40
  5adc85:	0f b7 44 50 08       	movzx  eax,WORD PTR [rax+rdx*2+0x8]
  5adc8a:	0f bf d0             	movsx  edx,ax
  5adc8d:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  5adc90:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adc94:	48 63 c9             	movsxd rcx,ecx
  5adc97:	48 83 c1 40          	add    rcx,0x40
  5adc9b:	0f b7 04 48          	movzx  eax,WORD PTR [rax+rcx*2]
  5adc9f:	98                   	cwde
  5adca0:	48 8b 4d b8          	mov    rcx,QWORD PTR [rbp-0x48]
  5adca4:	48 8d 99 d8 14 00 00 	lea    rbx,[rcx+0x14d8]
  5adcab:	41 b8 00 00 00 00    	mov    r8d,0x0
  5adcb1:	b9 01 00 00 00       	mov    ecx,0x1
  5adcb6:	89 c6                	mov    esi,eax
  5adcb8:	48 89 df             	mov    rdi,rbx
  5adcbb:	e8 8c 51 10 00       	call   6b2e4c
  5adcc0:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  5adcc3:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5adcc6:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adcca:	48 63 d2             	movsxd rdx,edx
  5adccd:	48 83 c2 40          	add    rdx,0x40
  5adcd1:	0f b7 04 50          	movzx  eax,WORD PTR [rax+rdx*2]
  5adcd5:	0f bf d0             	movsx  edx,ax
  5adcd8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5adcdc:	48 63 c9             	movsxd rcx,ecx
  5adcdf:	48 81 c1 c8 03 00 00 	add    rcx,0x3c8
  5adce6:	89 54 88 0c          	mov    DWORD PTR [rax+rcx*4+0xc],edx
  5adcea:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  5adced:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5adcf0:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adcf4:	48 63 d2             	movsxd rdx,edx
  5adcf7:	48 83 c2 40          	add    rdx,0x40
  5adcfb:	0f b7 44 50 08       	movzx  eax,WORD PTR [rax+rdx*2+0x8]
  5add00:	0f bf d0             	movsx  edx,ax
  5add03:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5add07:	48 63 c9             	movsxd rcx,ecx
  5add0a:	48 81 c1 cc 03 00 00 	add    rcx,0x3cc
  5add11:	89 54 88 0c          	mov    DWORD PTR [rax+rcx*4+0xc],edx
  5add15:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  5add18:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5add1b:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  5add1f:	48 98                	cdqe
  5add21:	0f b6 84 02 90 00 00 	movzx  eax,BYTE PTR [rdx+rax*1+0x90]
  5add28:	00 
  5add29:	0f be d0             	movsx  edx,al
  5add2c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5add30:	48 63 c9             	movsxd rcx,ecx
  5add33:	48 81 c1 d0 03 00 00 	add    rcx,0x3d0
  5add3a:	89 54 88 0c          	mov    DWORD PTR [rax+rcx*4+0xc],edx
  5add3e:	83 45 d4 01          	add    DWORD PTR [rbp-0x2c],0x1
  5add42:	83 7d d4 03          	cmp    DWORD PTR [rbp-0x2c],0x3
  5add46:	0f 9e c0             	setle  al
  5add49:	84 c0                	test   al,al
  5add4b:	0f 85 a7 fe ff ff    	jne    5adbf8
