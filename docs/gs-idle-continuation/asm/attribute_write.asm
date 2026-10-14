
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000060abe0:
  60abe0:	55                   	push   %rbp
  60abe1:	48 89 e5             	mov    %rsp,%rbp
  60abe4:	41 54                	push   %r12
  60abe6:	53                   	push   %rbx
  60abe7:	48 81 ec b0 00 00 00 	sub    $0xb0,%rsp
  60abee:	48 89 7d 98          	mov    %rdi,-0x68(%rbp)
  60abf2:	89 75 94             	mov    %esi,-0x6c(%rbp)
  60abf5:	89 55 90             	mov    %edx,-0x70(%rbp)
  60abf8:	89 4d 8c             	mov    %ecx,-0x74(%rbp)
  60abfb:	83 7d 8c 00          	cmpl   $0x0,-0x74(%rbp)
  60abff:	0f 84 dc 00 00 00    	je     60ace1
  60ac05:	8b 55 94             	mov    -0x6c(%rbp),%edx
  60ac08:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60ac0c:	48 63 d2             	movslq %edx,%rdx
  60ac0f:	8b 04 90             	mov    (%rax,%rdx,4),%eax
  60ac12:	85 c0                	test   %eax,%eax
  60ac14:	7e 50                	jle    60ac66
  60ac16:	83 7d 90 00          	cmpl   $0x0,-0x70(%rbp)
  60ac1a:	7e 4a                	jle    60ac66
  60ac1c:	8b 5d 94             	mov    -0x6c(%rbp),%ebx
  60ac1f:	8b 55 94             	mov    -0x6c(%rbp),%edx
  60ac22:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60ac26:	48 63 d2             	movslq %edx,%rdx
  60ac29:	8b 04 90             	mov    (%rax,%rdx,4),%eax
  60ac2c:	89 c1                	mov    %eax,%ecx
  60ac2e:	03 4d 90             	add    -0x70(%rbp),%ecx
  60ac31:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60ac35:	48 63 d3             	movslq %ebx,%rdx
  60ac38:	89 0c 90             	mov    %ecx,(%rax,%rdx,4)
  60ac3b:	8b 55 94             	mov    -0x6c(%rbp),%edx
  60ac3e:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60ac42:	48 63 d2             	movslq %edx,%rdx
  60ac45:	8b 04 90             	mov    (%rax,%rdx,4),%eax
  60ac48:	85 c0                	test   %eax,%eax
  60ac4a:	0f 8f a3 00 00 00    	jg     60acf3
  60ac50:	8b 55 94             	mov    -0x6c(%rbp),%edx
  60ac53:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60ac57:	48 63 d2             	movslq %edx,%rdx
  60ac5a:	c7 04 90 ff ff ff 7f 	movl   $0x7fffffff,(%rax,%rdx,4)
  60ac61:	e9 91 00 00 00       	jmp    60acf7
  60ac66:	8b 55 94             	mov    -0x6c(%rbp),%edx
  60ac69:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60ac6d:	48 63 d2             	movslq %edx,%rdx
  60ac70:	8b 04 90             	mov    (%rax,%rdx,4),%eax
  60ac73:	85 c0                	test   %eax,%eax
  60ac75:	79 49                	jns    60acc0
  60ac77:	83 7d 90 00          	cmpl   $0x0,-0x70(%rbp)
  60ac7b:	79 43                	jns    60acc0
  60ac7d:	8b 5d 94             	mov    -0x6c(%rbp),%ebx
  60ac80:	8b 55 94             	mov    -0x6c(%rbp),%edx
  60ac83:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60ac87:	48 63 d2             	movslq %edx,%rdx
  60ac8a:	8b 04 90             	mov    (%rax,%rdx,4),%eax
  60ac8d:	89 c1                	mov    %eax,%ecx
  60ac8f:	03 4d 90             	add    -0x70(%rbp),%ecx
  60ac92:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60ac96:	48 63 d3             	movslq %ebx,%rdx
  60ac99:	89 0c 90             	mov    %ecx,(%rax,%rdx,4)
  60ac9c:	8b 55 94             	mov    -0x6c(%rbp),%edx
  60ac9f:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60aca3:	48 63 d2             	movslq %edx,%rdx
  60aca6:	8b 04 90             	mov    (%rax,%rdx,4),%eax
  60aca9:	85 c0                	test   %eax,%eax
  60acab:	78 49                	js     60acf6
  60acad:	8b 55 94             	mov    -0x6c(%rbp),%edx
  60acb0:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60acb4:	48 63 d2             	movslq %edx,%rdx
  60acb7:	c7 04 90 00 00 00 80 	movl   $0x80000000,(%rax,%rdx,4)
  60acbe:	eb 37                	jmp    60acf7
  60acc0:	8b 5d 94             	mov    -0x6c(%rbp),%ebx
  60acc3:	8b 55 94             	mov    -0x6c(%rbp),%edx
  60acc6:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60acca:	48 63 d2             	movslq %edx,%rdx
  60accd:	8b 04 90             	mov    (%rax,%rdx,4),%eax
  60acd0:	89 c1                	mov    %eax,%ecx
  60acd2:	03 4d 90             	add    -0x70(%rbp),%ecx
  60acd5:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60acd9:	48 63 d3             	movslq %ebx,%rdx
  60acdc:	89 0c 90             	mov    %ecx,(%rax,%rdx,4)
  60acdf:	eb 16                	jmp    60acf7
  60ace1:	8b 55 94             	mov    -0x6c(%rbp),%edx
  60ace4:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60ace8:	48 63 d2             	movslq %edx,%rdx
  60aceb:	8b 4d 90             	mov    -0x70(%rbp),%ecx
  60acee:	89 0c 90             	mov    %ecx,(%rax,%rdx,4)
  60acf1:	eb 04                	jmp    60acf7
  60acf3:	90                   	nop
  60acf4:	eb 01                	jmp    60acf7
  60acf6:	90                   	nop
  60acf7:	81 7d 94 c1 00 00 00 	cmpl   $0xc1,-0x6c(%rbp)
  60acfe:	75 69                	jne    60ad69
  60ad00:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60ad04:	48 8b 80 90 0a 00 00 	mov    0xa90(%rax),%rax
  60ad0b:	48 89 c7             	mov    %rax,%rdi
  60ad0e:	e8 81 4e ff ff       	call   5ffb94
  60ad13:	48 89 45 c8          	mov    %rax,-0x38(%rbp)
  60ad17:	48 83 7d c8 00       	cmpq   $0x0,-0x38(%rbp)
  60ad1c:	0f 84 23 05 00 00    	je     60b245
  60ad22:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60ad26:	8b 80 04 03 00 00    	mov    0x304(%rax),%eax
  60ad2c:	83 e0 08             	and    $0x8,%eax
  60ad2f:	85 c0                	test   %eax,%eax
  60ad31:	74 1b                	je     60ad4e
  60ad33:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  60ad37:	ba 01 00 00 00       	mov    $0x1,%edx
  60ad3c:	be 02 00 00 00       	mov    $0x2,%esi
  60ad41:	48 89 c7             	mov    %rax,%rdi
  60ad44:	e8 b3 9b ed ff       	call   4e48fc
  60ad49:	e9 f7 04 00 00       	jmp    60b245
  60ad4e:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  60ad52:	ba 00 00 00 00       	mov    $0x0,%edx
  60ad57:	be 02 00 00 00       	mov    $0x2,%esi
  60ad5c:	48 89 c7             	mov    %rax,%rdi
  60ad5f:	e8 98 9b ed ff       	call   4e48fc
  60ad64:	e9 dc 04 00 00       	jmp    60b245
  60ad69:	81 7d 94 c2 00 00 00 	cmpl   $0xc2,-0x6c(%rbp)
  60ad70:	75 69                	jne    60addb
  60ad72:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60ad76:	48 8b 80 90 0a 00 00 	mov    0xa90(%rax),%rax
  60ad7d:	48 89 c7             	mov    %rax,%rdi
  60ad80:	e8 0f 4e ff ff       	call   5ffb94
  60ad85:	48 89 45 d0          	mov    %rax,-0x30(%rbp)
  60ad89:	48 83 7d d0 00       	cmpq   $0x0,-0x30(%rbp)
  60ad8e:	0f 84 b1 04 00 00    	je     60b245
  60ad94:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60ad98:	8b 80 08 03 00 00    	mov    0x308(%rax),%eax
  60ad9e:	83 e0 01             	and    $0x1,%eax
  60ada1:	84 c0                	test   %al,%al
  60ada3:	74 1b                	je     60adc0
  60ada5:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  60ada9:	ba 01 00 00 00       	mov    $0x1,%edx
  60adae:	be 02 00 00 00       	mov    $0x2,%esi
  60adb3:	48 89 c7             	mov    %rax,%rdi
  60adb6:	e8 41 9b ed ff       	call   4e48fc
  60adbb:	e9 85 04 00 00       	jmp    60b245
  60adc0:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  60adc4:	ba 00 00 00 00       	mov    $0x0,%edx
  60adc9:	be 02 00 00 00       	mov    $0x2,%esi
  60adce:	48 89 c7             	mov    %rax,%rdi
  60add1:	e8 26 9b ed ff       	call   4e48fc
  60add6:	e9 6a 04 00 00       	jmp    60b245
  60addb:	83 7d 94 02          	cmpl   $0x2,-0x6c(%rbp)
  60addf:	0f 85 29 02 00 00    	jne    60b00e
  60ade5:	83 7d 90 00          	cmpl   $0x0,-0x70(%rbp)
  60ade9:	79 4a                	jns    60ae35
  60adeb:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60adef:	8b 80 a0 02 00 00    	mov    0x2a0(%rax),%eax
  60adf5:	c1 f8 06             	sar    $0x6,%eax
  60adf8:	83 f8 03             	cmp    $0x3,%eax
  60adfb:	75 38                	jne    60ae35
  60adfd:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60ae01:	8b 80 d4 05 00 00    	mov    0x5d4(%rax),%eax
  60ae07:	89 c7                	mov    %eax,%edi
  60ae09:	e8 f2 9b ec ff       	call   4d4a00
  60ae0e:	85 c0                	test   %eax,%eax
  60ae10:	0f 94 c0             	sete   %al
  60ae13:	84 c0                	test   %al,%al
  60ae15:	74 1e                	je     60ae35
  60ae17:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60ae1b:	48 8b 80 90 0a 00 00 	mov    0xa90(%rax),%rax
  60ae22:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  60ae28:	be 64 00 00 00       	mov    $0x64,%esi
  60ae2d:	48 89 c7             	mov    %rax,%rdi
  60ae30:	e8 5f 39 00 00       	call   60e794
  60ae35:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60ae39:	8b 80 20 06 00 00    	mov    0x620(%rax),%eax
  60ae3f:	85 c0                	test   %eax,%eax
  60ae41:	75 0e                	jne    60ae51
  60ae43:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60ae47:	8b 80 24 06 00 00    	mov    0x624(%rax),%eax
  60ae4d:	85 c0                	test   %eax,%eax
  60ae4f:	74 0c                	je     60ae5d
  60ae51:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60ae55:	48 89 c7             	mov    %rax,%rdi
  60ae58:	e8 21 ed ff ff       	call   609b7e
  60ae5d:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60ae61:	8b 80 6c 04 00 00    	mov    0x46c(%rax),%eax
  60ae67:	85 c0                	test   %eax,%eax
  60ae69:	7e 4c                	jle    60aeb7
  60ae6b:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60ae6f:	8b 40 08             	mov    0x8(%rax),%eax
  60ae72:	85 c0                	test   %eax,%eax
  60ae74:	7f 41                	jg     60aeb7
  60ae76:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60ae7a:	c7 40 08 01 00 00 00 	movl   $0x1,0x8(%rax)
  60ae81:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60ae85:	8b 80 6c 04 00 00    	mov    0x46c(%rax),%eax
  60ae8b:	8d 50 ff             	lea    -0x1(%rax),%edx
  60ae8e:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60ae92:	89 90 6c 04 00 00    	mov    %edx,0x46c(%rax)
  60ae98:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60ae9c:	8b 80 6c 04 00 00    	mov    0x46c(%rax),%eax
  60aea2:	85 c0                	test   %eax,%eax
  60aea4:	7f 11                	jg     60aeb7
  60aea6:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60aeaa:	be 17 01 00 00       	mov    $0x117,%esi
  60aeaf:	48 89 c7             	mov    %rax,%rdi
  60aeb2:	e8 dd 38 00 00       	call   60e794
  60aeb7:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60aebb:	8b 80 70 04 00 00    	mov    0x470(%rax),%eax
  60aec1:	85 c0                	test   %eax,%eax
  60aec3:	7e 2d                	jle    60aef2
  60aec5:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60aec9:	8b 40 08             	mov    0x8(%rax),%eax
  60aecc:	85 c0                	test   %eax,%eax
  60aece:	7f 22                	jg     60aef2
  60aed0:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60aed4:	8b 90 70 04 00 00    	mov    0x470(%rax),%edx
  60aeda:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60aede:	89 50 08             	mov    %edx,0x8(%rax)
  60aee1:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60aee5:	be 18 01 00 00       	mov    $0x118,%esi
  60aeea:	48 89 c7             	mov    %rax,%rdi
  60aeed:	e8 a2 38 00 00       	call   60e794
  60aef2:	83 7d 90 00          	cmpl   $0x0,-0x70(%rbp)
  60aef6:	79 35                	jns    60af2d
  60aef8:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60aefc:	8b 40 08             	mov    0x8(%rax),%eax
  60aeff:	85 c0                	test   %eax,%eax
  60af01:	7e 2a                	jle    60af2d
  60af03:	8b 45 90             	mov    -0x70(%rbp),%eax
  60af06:	f7 d8                	neg    %eax
  60af08:	48 8b 55 98          	mov    -0x68(%rbp),%rdx
  60af0c:	48 8d 9a 70 0a 00 00 	lea    0xa70(%rdx),%rbx
  60af13:	41 b8 00 00 00 00    	mov    $0x0,%r8d
  60af19:	89 c1                	mov    %eax,%ecx
  60af1b:	ba 00 00 00 00       	mov    $0x0,%edx
  60af20:	be 00 00 00 00       	mov    $0x0,%esi
  60af25:	48 89 df             	mov    %rbx,%rdi
  60af28:	e8 37 cf 50 00       	call   b17e64
  60af2d:	83 7d 90 00          	cmpl   $0x0,-0x70(%rbp)
  60af31:	0f 89 0e 03 00 00    	jns    60b245
  60af37:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60af3b:	48 8b 80 90 0a 00 00 	mov    0xa90(%rax),%rax
  60af42:	8b 80 04 11 00 00    	mov    0x1104(%rax),%eax
  60af48:	85 c0                	test   %eax,%eax
  60af4a:	0f 84 f5 02 00 00    	je     60b245
  60af50:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60af54:	48 8b 80 90 0a 00 00 	mov    0xa90(%rax),%rax
  60af5b:	8b 90 40 12 00 00    	mov    0x1240(%rax),%edx
  60af61:	48 8b 05 60 35 88 01 	mov    0x1883560(%rip),%rax        # 1e8e4c8
  60af68:	48 8b 80 e8 a9 12 00 	mov    0x12a9e8(%rax),%rax
  60af6f:	89 d6                	mov    %edx,%esi
  60af71:	48 89 c7             	mov    %rax,%rdi
  60af74:	e8 b5 04 eb ff       	call   4bb42e
  60af79:	48 89 45 d8          	mov    %rax,-0x28(%rbp)
  60af7d:	48 83 7d d8 00       	cmpq   $0x0,-0x28(%rbp)
  60af82:	74 0e                	je     60af92
  60af84:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  60af88:	48 89 c7             	mov    %rax,%rdi
  60af8b:	e8 fc 5b fc ff       	call   5d0b8c
  60af90:	eb 04                	jmp    60af96
  60af92:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  60af96:	48 89 45 d8          	mov    %rax,-0x28(%rbp)
  60af9a:	48 83 7d d8 00       	cmpq   $0x0,-0x28(%rbp)
  60af9f:	74 0e                	je     60afaf
  60afa1:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  60afa5:	48 89 c7             	mov    %rax,%rdi
  60afa8:	e8 2f ef ea ff       	call   4b9edc
  60afad:	eb 05                	jmp    60afb4
  60afaf:	b8 00 00 00 00       	mov    $0x0,%eax
  60afb4:	89 45 e0             	mov    %eax,-0x20(%rbp)
  60afb7:	8b 45 90             	mov    -0x70(%rbp),%eax
  60afba:	89 c3                	mov    %eax,%ebx
  60afbc:	f7 db                	neg    %ebx
  60afbe:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60afc2:	48 8b 80 90 0a 00 00 	mov    0xa90(%rax),%rax
  60afc9:	48 89 c7             	mov    %rax,%rdi
  60afcc:	e8 eb 98 ec ff       	call   4d48bc
  60afd1:	89 c2                	mov    %eax,%edx
  60afd3:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60afd7:	48 8b 80 90 0a 00 00 	mov    0xa90(%rax),%rax
  60afde:	8b 80 04 11 00 00    	mov    0x1104(%rax),%eax
  60afe4:	8b 4d e0             	mov    -0x20(%rbp),%ecx
  60afe7:	41 89 c9             	mov    %ecx,%r9d
  60afea:	41 89 d8             	mov    %ebx,%r8d
  60afed:	89 d1                	mov    %edx,%ecx
  60afef:	48 8d 15 0a 1a d9 00 	lea    0xd91a0a(%rip),%rdx        # 139ca00
  60aff6:	48 8d 35 07 1a d9 00 	lea    0xd91a07(%rip),%rsi        # 139ca04
  60affd:	89 c7                	mov    %eax,%edi
  60afff:	b8 00 00 00 00       	mov    $0x0,%eax
  60b004:	e8 0c 2c 1e 00       	call   7edc15
  60b009:	e9 37 02 00 00       	jmp    60b245
  60b00e:	81 7d 94 5f 01 00 00 	cmpl   $0x15f,-0x6c(%rbp)
  60b015:	0f 85 00 02 00 00    	jne    60b21b
  60b01b:	83 7d 90 00          	cmpl   $0x0,-0x70(%rbp)
  60b01f:	0f 89 20 02 00 00    	jns    60b245
  60b025:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60b029:	8b 80 7c 05 00 00    	mov    0x57c(%rax),%eax
  60b02f:	85 c0                	test   %eax,%eax
  60b031:	0f 88 e8 00 00 00    	js     60b11f
  60b037:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60b03b:	8b 80 c4 05 00 00    	mov    0x5c4(%rax),%eax
  60b041:	85 c0                	test   %eax,%eax
  60b043:	0f 8e d6 00 00 00    	jle    60b11f
  60b049:	8b 45 90             	mov    -0x70(%rbp),%eax
  60b04c:	89 c2                	mov    %eax,%edx
  60b04e:	f7 da                	neg    %edx
  60b050:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60b054:	8b 80 c4 05 00 00    	mov    0x5c4(%rax),%eax
  60b05a:	0f af c2             	imul   %edx,%eax
  60b05d:	89 45 e4             	mov    %eax,-0x1c(%rbp)
  60b060:	8b 55 e4             	mov    -0x1c(%rbp),%edx
  60b063:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60b067:	b9 01 00 00 00       	mov    $0x1,%ecx
  60b06c:	be 02 00 00 00       	mov    $0x2,%esi
  60b071:	48 89 c7             	mov    %rax,%rdi
  60b074:	e8 67 fb ff ff       	call   60abe0
  60b079:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60b07d:	48 8b 80 90 0a 00 00 	mov    0xa90(%rax),%rax
  60b084:	48 85 c0             	test   %rax,%rax
  60b087:	74 32                	je     60b0bb
  60b089:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60b08d:	48 8b 80 90 0a 00 00 	mov    0xa90(%rax),%rax
  60b094:	48 89 c7             	mov    %rax,%rdi
  60b097:	e8 f8 4a ff ff       	call   5ffb94
  60b09c:	48 85 c0             	test   %rax,%rax
  60b09f:	74 1a                	je     60b0bb
  60b0a1:	48 8b 05 20 34 88 01 	mov    0x1883420(%rip),%rax        # 1e8e4c8
  60b0a8:	48 8b 80 20 0b 13 00 	mov    0x130b20(%rax),%rax
  60b0af:	48 85 c0             	test   %rax,%rax
  60b0b2:	74 07                	je     60b0bb
  60b0b4:	b8 01 00 00 00       	mov    $0x1,%eax
  60b0b9:	eb 05                	jmp    60b0c0
  60b0bb:	b8 00 00 00 00       	mov    $0x0,%eax
  60b0c0:	84 c0                	test   %al,%al
  60b0c2:	74 5b                	je     60b11f
  60b0c4:	c6 45 b0 35          	movb   $0x35,-0x50(%rbp)
  60b0c8:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60b0cc:	48 8b 80 90 0a 00 00 	mov    0xa90(%rax),%rax
  60b0d3:	48 89 c7             	mov    %rax,%rdi
  60b0d6:	e8 ef ed ea ff       	call   4b9eca
  60b0db:	89 45 b1             	mov    %eax,-0x4f(%rbp)
  60b0de:	8b 45 e4             	mov    -0x1c(%rbp),%eax
  60b0e1:	89 45 b5             	mov    %eax,-0x4b(%rbp)
  60b0e4:	c6 45 b9 01          	movb   $0x1,-0x47(%rbp)
  60b0e8:	48 8b 05 d9 33 88 01 	mov    0x18833d9(%rip),%rax        # 1e8e4c8
  60b0ef:	48 8b 98 20 0b 13 00 	mov    0x130b20(%rax),%rbx
  60b0f6:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60b0fa:	48 8b 80 90 0a 00 00 	mov    0xa90(%rax),%rax
  60b101:	48 89 c7             	mov    %rax,%rdi
  60b104:	e8 8b 4a ff ff       	call   5ffb94
  60b109:	8b 80 fc 02 00 00    	mov    0x2fc(%rax),%eax
  60b10f:	48 8d 4d b0          	lea    -0x50(%rbp),%rcx
  60b113:	ba 0a 00 00 00       	mov    $0xa,%edx
  60b118:	48 89 ce             	mov    %rcx,%rsi
  60b11b:	89 c7                	mov    %eax,%edi
  60b11d:	ff d3                	call   *%rbx
  60b11f:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60b123:	8b 80 7c 05 00 00    	mov    0x57c(%rax),%eax
  60b129:	85 c0                	test   %eax,%eax
  60b12b:	0f 88 14 01 00 00    	js     60b245
  60b131:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60b135:	8b 80 14 06 00 00    	mov    0x614(%rax),%eax
  60b13b:	85 c0                	test   %eax,%eax
  60b13d:	0f 84 02 01 00 00    	je     60b245
  60b143:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60b147:	8b 80 14 06 00 00    	mov    0x614(%rax),%eax
  60b14d:	25 ff ff 00 00       	and    $0xffff,%eax
  60b152:	89 45 e8             	mov    %eax,-0x18(%rbp)
  60b155:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60b159:	8b 80 14 06 00 00    	mov    0x614(%rax),%eax
  60b15f:	c1 e8 10             	shr    $0x10,%eax
  60b162:	89 45 ec             	mov    %eax,-0x14(%rbp)
  60b165:	83 7d e8 00          	cmpl   $0x0,-0x18(%rbp)
  60b169:	0f 8e d6 00 00 00    	jle    60b245
  60b16f:	83 7d ec 00          	cmpl   $0x0,-0x14(%rbp)
  60b173:	0f 8e cc 00 00 00    	jle    60b245
  60b179:	66 c7 45 a0 01 00    	movw   $0x1,-0x60(%rbp)
  60b17f:	8b 45 e8             	mov    -0x18(%rbp),%eax
  60b182:	89 45 a4             	mov    %eax,-0x5c(%rbp)
  60b185:	8b 55 ec             	mov    -0x14(%rbp),%edx
  60b188:	89 d0                	mov    %edx,%eax
  60b18a:	c1 e0 03             	shl    $0x3,%eax
  60b18d:	01 d0                	add    %edx,%eax
  60b18f:	01 c0                	add    %eax,%eax
  60b191:	41 89 c4             	mov    %eax,%r12d
  60b194:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60b198:	be a4 01 00 00       	mov    $0x1a4,%esi
  60b19d:	48 89 c7             	mov    %rax,%rdi
  60b1a0:	e8 37 35 00 00       	call   60e6dc
  60b1a5:	05 00 00 01 00       	add    $0x10000,%eax
  60b1aa:	89 c3                	mov    %eax,%ebx
  60b1ac:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60b1b0:	48 8b 80 90 0a 00 00 	mov    0xa90(%rax),%rax
  60b1b7:	48 89 c7             	mov    %rax,%rdi
  60b1ba:	e8 fd 96 ec ff       	call   4d48bc
  60b1bf:	48 8d 55 a0          	lea    -0x60(%rbp),%rdx
  60b1c3:	c7 44 24 30 00 00 00 	movl   $0x0,0x30(%rsp)
  60b1ca:	00 
  60b1cb:	c7 44 24 28 00 00 00 	movl   $0x0,0x28(%rsp)
  60b1d2:	00 
  60b1d3:	c7 44 24 20 00 00 00 	movl   $0x0,0x20(%rsp)
  60b1da:	00 
  60b1db:	c7 44 24 18 00 00 00 	movl   $0x0,0x18(%rsp)
  60b1e2:	00 
  60b1e3:	c7 44 24 10 01 00 00 	movl   $0x1,0x10(%rsp)
  60b1ea:	00 
  60b1eb:	c7 44 24 08 01 00 00 	movl   $0x1,0x8(%rsp)
  60b1f2:	00 
  60b1f3:	44 89 24 24          	mov    %r12d,(%rsp)
  60b1f7:	41 b9 01 00 00 00    	mov    $0x1,%r9d
  60b1fd:	49 89 d0             	mov    %rdx,%r8
  60b200:	b9 01 00 00 00       	mov    $0x1,%ecx
  60b205:	89 da                	mov    %ebx,%edx
  60b207:	89 c6                	mov    %eax,%esi
  60b209:	48 8b 05 d8 17 88 01 	mov    0x18817d8(%rip),%rax        # 1e8c9e8
  60b210:	48 8d 78 38          	lea    0x38(%rax),%rdi
  60b214:	e8 8b 41 10 00       	call   70f3a4
  60b219:	eb 2a                	jmp    60b245
  60b21b:	83 7d 94 2a          	cmpl   $0x2a,-0x6c(%rbp)
  60b21f:	74 18                	je     60b239
  60b221:	83 7d 94 30          	cmpl   $0x30,-0x6c(%rbp)
  60b225:	74 12                	je     60b239
  60b227:	81 7d 94 d2 01 00 00 	cmpl   $0x1d2,-0x6c(%rbp)
  60b22e:	74 09                	je     60b239
  60b230:	81 7d 94 d0 01 00 00 	cmpl   $0x1d0,-0x6c(%rbp)
  60b237:	75 0c                	jne    60b245
  60b239:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  60b23d:	48 89 c7             	mov    %rax,%rdi
  60b240:	e8 93 f4 ff ff       	call   60a6d8
  60b245:	48 81 c4 b0 00 00 00 	add    $0xb0,%rsp
  60b24c:	5b                   	pop    %rbx
  60b24d:	41 5c                	pop    %r12
  60b24f:	c9                   	leave
  60b250:	c3                   	ret
