
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000060abe0:
  60abe0:	55                   	push   rbp
  60abe1:	48 89 e5             	mov    rbp,rsp
  60abe4:	41 54                	push   r12
  60abe6:	53                   	push   rbx
  60abe7:	48 81 ec b0 00 00 00 	sub    rsp,0xb0
  60abee:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  60abf2:	89 75 94             	mov    DWORD PTR [rbp-0x6c],esi
  60abf5:	89 55 90             	mov    DWORD PTR [rbp-0x70],edx
  60abf8:	89 4d 8c             	mov    DWORD PTR [rbp-0x74],ecx
  60abfb:	83 7d 8c 00          	cmp    DWORD PTR [rbp-0x74],0x0
  60abff:	0f 84 dc 00 00 00    	je     60ace1
  60ac05:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  60ac08:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ac0c:	48 63 d2             	movsxd rdx,edx
  60ac0f:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  60ac12:	85 c0                	test   eax,eax
  60ac14:	7e 50                	jle    60ac66
  60ac16:	83 7d 90 00          	cmp    DWORD PTR [rbp-0x70],0x0
  60ac1a:	7e 4a                	jle    60ac66
  60ac1c:	8b 5d 94             	mov    ebx,DWORD PTR [rbp-0x6c]
  60ac1f:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  60ac22:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ac26:	48 63 d2             	movsxd rdx,edx
  60ac29:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  60ac2c:	89 c1                	mov    ecx,eax
  60ac2e:	03 4d 90             	add    ecx,DWORD PTR [rbp-0x70]
  60ac31:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ac35:	48 63 d3             	movsxd rdx,ebx
  60ac38:	89 0c 90             	mov    DWORD PTR [rax+rdx*4],ecx
  60ac3b:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  60ac3e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ac42:	48 63 d2             	movsxd rdx,edx
  60ac45:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  60ac48:	85 c0                	test   eax,eax
  60ac4a:	0f 8f a3 00 00 00    	jg     60acf3
  60ac50:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  60ac53:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ac57:	48 63 d2             	movsxd rdx,edx
  60ac5a:	c7 04 90 ff ff ff 7f 	mov    DWORD PTR [rax+rdx*4],0x7fffffff
  60ac61:	e9 91 00 00 00       	jmp    60acf7
  60ac66:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  60ac69:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ac6d:	48 63 d2             	movsxd rdx,edx
  60ac70:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  60ac73:	85 c0                	test   eax,eax
  60ac75:	79 49                	jns    60acc0
  60ac77:	83 7d 90 00          	cmp    DWORD PTR [rbp-0x70],0x0
  60ac7b:	79 43                	jns    60acc0
  60ac7d:	8b 5d 94             	mov    ebx,DWORD PTR [rbp-0x6c]
  60ac80:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  60ac83:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ac87:	48 63 d2             	movsxd rdx,edx
  60ac8a:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  60ac8d:	89 c1                	mov    ecx,eax
  60ac8f:	03 4d 90             	add    ecx,DWORD PTR [rbp-0x70]
  60ac92:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ac96:	48 63 d3             	movsxd rdx,ebx
  60ac99:	89 0c 90             	mov    DWORD PTR [rax+rdx*4],ecx
  60ac9c:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  60ac9f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60aca3:	48 63 d2             	movsxd rdx,edx
  60aca6:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  60aca9:	85 c0                	test   eax,eax
  60acab:	78 49                	js     60acf6
  60acad:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  60acb0:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60acb4:	48 63 d2             	movsxd rdx,edx
  60acb7:	c7 04 90 00 00 00 80 	mov    DWORD PTR [rax+rdx*4],0x80000000
  60acbe:	eb 37                	jmp    60acf7
  60acc0:	8b 5d 94             	mov    ebx,DWORD PTR [rbp-0x6c]
  60acc3:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  60acc6:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60acca:	48 63 d2             	movsxd rdx,edx
  60accd:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  60acd0:	89 c1                	mov    ecx,eax
  60acd2:	03 4d 90             	add    ecx,DWORD PTR [rbp-0x70]
  60acd5:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60acd9:	48 63 d3             	movsxd rdx,ebx
  60acdc:	89 0c 90             	mov    DWORD PTR [rax+rdx*4],ecx
  60acdf:	eb 16                	jmp    60acf7
  60ace1:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  60ace4:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ace8:	48 63 d2             	movsxd rdx,edx
  60aceb:	8b 4d 90             	mov    ecx,DWORD PTR [rbp-0x70]
  60acee:	89 0c 90             	mov    DWORD PTR [rax+rdx*4],ecx
  60acf1:	eb 04                	jmp    60acf7
  60acf3:	90                   	nop
  60acf4:	eb 01                	jmp    60acf7
  60acf6:	90                   	nop
  60acf7:	81 7d 94 c1 00 00 00 	cmp    DWORD PTR [rbp-0x6c],0xc1
  60acfe:	75 69                	jne    60ad69
  60ad00:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ad04:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60ad0b:	48 89 c7             	mov    rdi,rax
  60ad0e:	e8 81 4e ff ff       	call   5ffb94
  60ad13:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  60ad17:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  60ad1c:	0f 84 23 05 00 00    	je     60b245
  60ad22:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ad26:	8b 80 04 03 00 00    	mov    eax,DWORD PTR [rax+0x304]
  60ad2c:	83 e0 08             	and    eax,0x8
  60ad2f:	85 c0                	test   eax,eax
  60ad31:	74 1b                	je     60ad4e
  60ad33:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60ad37:	ba 01 00 00 00       	mov    edx,0x1
  60ad3c:	be 02 00 00 00       	mov    esi,0x2
  60ad41:	48 89 c7             	mov    rdi,rax
  60ad44:	e8 b3 9b ed ff       	call   4e48fc
  60ad49:	e9 f7 04 00 00       	jmp    60b245
  60ad4e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60ad52:	ba 00 00 00 00       	mov    edx,0x0
  60ad57:	be 02 00 00 00       	mov    esi,0x2
  60ad5c:	48 89 c7             	mov    rdi,rax
  60ad5f:	e8 98 9b ed ff       	call   4e48fc
  60ad64:	e9 dc 04 00 00       	jmp    60b245
